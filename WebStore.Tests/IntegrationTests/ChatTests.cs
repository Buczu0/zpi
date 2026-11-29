using System.Net;
using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Threading.Channels;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using WebStore.Model.DataModels;
using WebStore.Tests.Infrastructure;
using WebStore.Web.Chat;

namespace WebStore.Tests.IntegrationTests;

[Trait("Category", "SqlServer")]
public sealed class ChatTests
{
    [Fact]
    public async Task Group_migration_preserves_accounts_and_business_data()
    {
        using var data = new TestEnvironment(sqlServer: true);
        var migrator = data.Db.Database.GetService<IMigrator>();
        await migrator.MigrateAsync("20261128123353_ArchiveInvoices");
        var people = await data.Db.Users.OrderBy(user => user.Id).Select(user => user.Id).ToArrayAsync();
        var products = await data.Db.Products.OrderBy(product => product.Id).Select(product => product.Name).ToArrayAsync();
        await migrator.MigrateAsync();
        Assert.Equal(people, await data.Db.Users.OrderBy(user => user.Id).Select(user => user.Id).ToArrayAsync());
        Assert.Equal(products, await data.Db.Products.OrderBy(product => product.Id).Select(product => product.Name).ToArrayAsync());
        Assert.Empty(await data.Db.ChatGroupMembers.ToListAsync());
    }

    [Fact]
    public async Task Demo_seed_refuses_to_write_to_another_database()
    {
        await using var host = new ApiTestHost(settings: new() { ["Lab5Demo:Enabled"] = "true" });
        var error = Assert.ThrowsAny<Exception>(() => host.Start());
        Assert.Contains("WebStoreLab5Demo", error.ToString());
        Assert.Equal(5, host.Data.InNewContext(db => db.Users.Count()));
        Assert.Equal(0, host.Data.InNewContext(db => db.ChatGroups.Count()));
    }

    [Fact]
    public async Task Directory_and_hub_reject_guests_and_inactive_accounts()
    {
        await using var host = new ApiTestHost();
        host.Start();
        await host.SeedAccountsAsync();
        using var guestDirectory = await host.Client.GetAsync(ChatHub.DirectoryPath);
        using var guestHub = await host.Client.PostAsync(ChatHub.Path + "/negotiate", null);
        Assert.Equal(HttpStatusCode.Unauthorized, guestDirectory.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, guestHub.StatusCode);
        var invalid = "niepoprawny";
        host.Client.DefaultRequestHeaders.Authorization = new("Bearer", invalid);
        using var invalidHub = await host.Client.PostAsync(ChatHub.Path + "/negotiate", null);
        Assert.Equal(HttpStatusCode.Unauthorized, invalidHub.StatusCode);

        var jwt = await host.AuthorizeAsync("reader@example.test");
        using var open = await host.Client.GetAsync(ChatHub.DirectoryPath);
        Assert.Equal(HttpStatusCode.OK, open.StatusCode);
        var payload = await open.Content.ReadAsStringAsync();
        Assert.DoesNotContain("@example.test", payload);
        Assert.DoesNotContain("Password", payload, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("access_token", payload);
        Assert.DoesNotContain(jwt, payload);
        Assert.Equal(2, (await open.Content.ReadFromJsonAsync<ChatDirectory>())!.People.Count);
        using var adminResource = await host.Client.GetAsync("/api/ProductApi");
        Assert.Equal(HttpStatusCode.Forbidden, adminResource.StatusCode);

        await host.Data.Db.Users.Where(user => user.Email == "reader@example.test")
            .ExecuteUpdateAsync(update => update.SetProperty(user => user.LockoutEnd, host.Clock.Now.AddHours(1)));
        using var lockedDirectory = await host.Client.GetAsync(ChatHub.DirectoryPath);
        using var lockedHub = await host.Client.PostAsync(ChatHub.Path + "/negotiate", null);
        Assert.Equal(HttpStatusCode.Unauthorized, lockedDirectory.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, lockedHub.StatusCode);
    }

    [Theory]
    [InlineData(HttpTransportType.WebSockets)]
    [InlineData(HttpTransportType.LongPolling)]
    public async Task Delivers_only_to_current_recipients_and_validates_each_message(HttpTransportType transport)
    {
        await using var host = new ApiTestHost();
        host.Clock.Now = DateTimeOffset.UtcNow;
        host.Start();
        await host.SeedAccountsAsync();
        var accounts = await host.Data.Db.Users.Where(user => user.Email != null)
            .ToDictionaryAsync(user => user.Email!, user => user.Id);
        var aId = accounts["admin@example.test"];
        var bId = accounts["reader@example.test"];
        var cId = accounts["user@example.test"];
        var ab = new ChatGroup { Name = "A i B", Members = [new() { UserId = aId }, new() { UserId = bId }] };
        var bc = new ChatGroup { Name = "B i C", Members = [new() { UserId = bId }, new() { UserId = cId }] };
        host.Data.Db.ChatGroups.AddRange(ab, bc);
        await host.Data.Db.SaveChangesAsync();
        var aToken = await host.AuthorizeAsync();
        var aDirectory = (await host.Client.GetFromJsonAsync<ChatDirectory>(ChatHub.DirectoryPath))!;
        Assert.Equal(ab.Id, Assert.Single(aDirectory.Groups).Id);
        var bToken = await host.AuthorizeAsync("reader@example.test");
        var cToken = await host.AuthorizeAsync("user@example.test");
        await using var a = new ChatConnection(host, aToken, transport);
        await using var aSecond = new ChatConnection(host, aToken, transport);
        await using var b = new ChatConnection(host, bToken, transport);
        await using var c = new ChatConnection(host, cToken, transport);
        await Task.WhenAll(a.StartAsync(), aSecond.StartAsync(), b.StartAsync(), c.StartAsync());

        Assert.Null(await a.SendAsync("all", null, "  <>&  "));
        foreach (var client in new[] { a, aSecond, b, c }) await client.ExpectAsync(aId, "all", "<>&");
        Assert.Null(await a.SendAsync("person", bId, "prywatna"));
        foreach (var client in new[] { a, aSecond, b }) await client.ExpectAsync(aId, "person", "prywatna");
        Assert.Null(await a.SendAsync("group", ab.Id, "grupowa"));
        foreach (var client in new[] { a, aSecond, b }) await client.ExpectAsync(aId, "group", "grupowa");

        Assert.NotNull(await a.SendAsync("group", bc.Id, "obca grupa"));
        Assert.NotNull(await a.SendAsync("person", int.MaxValue, "nieznana osoba"));
        Assert.NotNull(await a.SendAsync("other", null, "zły tryb"));
        Assert.NotNull(await a.SendAsync("all", null, ""));
        Assert.NotNull(await a.SendAsync("all", null, "\u0085 \t"));
        Assert.NotNull(await a.SendAsync("all", null, new string('x', 1001)));

        Assert.Null(await a.SendAsync("all", null, "a"));
        foreach (var client in new[] { a, aSecond, b, c }) await client.ExpectAsync(aId, "all", "a");
        var longest = new string('x', 1000);
        Assert.Null(await a.SendAsync("all", null, " " + longest + " "));
        foreach (var client in new[] { a, aSecond, b, c }) await client.ExpectAsync(aId, "all", longest);

        await b.StopAsync();
        Assert.Null(await a.SendAsync("person", bId, "offline"));
        await a.ExpectAsync(aId, "person", "offline");
        await aSecond.ExpectAsync(aId, "person", "offline");
        await b.StartAsync();
        Assert.Null(await b.SendAsync("group", bc.Id, "po ponownym połączeniu"));
        await b.ExpectAsync(bId, "group", "po ponownym połączeniu");
        await c.ExpectAsync(bId, "group", "po ponownym połączeniu");

        await host.Data.Db.ChatGroupMembers.Where(member => member.GroupId == ab.Id && member.UserId == bId)
            .ExecuteDeleteAsync();
        Assert.NotNull(await b.SendAsync("group", ab.Id, "usunięte członkostwo"));
        Assert.Null(await a.SendAsync("group", ab.Id, "zmiana składu"));
        await a.ExpectAsync(aId, "group", "zmiana składu");
        await aSecond.ExpectAsync(aId, "group", "zmiana składu");
        Assert.Null(await c.SendAsync("all", null, "koniec"));
        foreach (var client in new[] { a, aSecond, b, c }) await client.ExpectAsync(cId, "all", "koniec");
    }

    private sealed class ChatConnection : IAsyncDisposable
    {
        private readonly Channel<ChatMessage> messages = Channel.CreateUnbounded<ChatMessage>();
        private readonly HubConnection connection;

        public ChatConnection(ApiTestHost host, string token, HttpTransportType transport)
        {
            connection = new HubConnectionBuilder().WithUrl(new Uri(host.Client.BaseAddress!, ChatHub.Path), options =>
            {
                options.Transports = transport;
                options.AccessTokenProvider = () => Task.FromResult<string?>(token);
                options.HttpMessageHandlerFactory = _ => host.Factory.Server.CreateHandler();
                options.WebSocketFactory = async (context, cancellation) =>
                {
                    var client = host.Factory.Server.CreateWebSocketClient();
                    var url = new UriBuilder(context.Uri);
                    url.Query = url.Query.TrimStart('?') + "&access_token=" + Uri.EscapeDataString(token);
                    return await client.ConnectAsync(url.Uri, cancellation);
                };
            }).Build();
            connection.On<ChatMessage>("ReceiveMessage", message => messages.Writer.TryWrite(message));
        }

        public Task StartAsync() => connection.StartAsync();
        public Task StopAsync() => connection.StopAsync();

        public async Task<string?> SendAsync(string mode, int? recipient, string text)
            => await connection.InvokeAsync<string?>("SendMessage", mode, recipient, text)
                .WaitAsync(TimeSpan.FromSeconds(10));

        public async Task ExpectAsync(int author, string mode, string text)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            var message = await messages.Reader.ReadAsync(timeout.Token);
            Assert.Equal(author, message.Author.Id);
            Assert.Equal(mode, message.Mode);
            Assert.Equal(text, message.Text);
        }

        public ValueTask DisposeAsync() => connection.DisposeAsync();
    }
}
