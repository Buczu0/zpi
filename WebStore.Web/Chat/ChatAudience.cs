using System.Globalization;
using System.Linq.Expressions;
using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using WebStore.DAL.EF;
using WebStore.Model.DataModels;

namespace WebStore.Web.Chat;

public sealed record ChatPerson(int Id, string FirstName, string LastName);
public sealed record ChatGroupChoice(int Id, string Name);
public sealed record ChatDirectory(ChatPerson Me, IReadOnlyList<ChatPerson> People, IReadOnlyList<ChatGroupChoice> Groups);

public sealed class ChatAudience(ApplicationDbContext db, TimeProvider clock)
{
    private IQueryable<User> ActiveUsers
    {
        get
        {
            var now = clock.GetUtcNow();
            return db.Users.AsNoTracking().Where(user => user.PasswordHash != null
                && (!user.LockoutEnabled || user.LockoutEnd == null || user.LockoutEnd <= now));
        }
    }

    private static readonly Expression<Func<User, ChatPerson>> Person
        = user => new ChatPerson(user.Id, user.FirstName, user.LastName);

    public Task<ChatPerson?> FindPersonAsync(int id, CancellationToken cancellation)
        => ActiveUsers.Where(user => user.Id == id).Select(Person).SingleOrDefaultAsync(cancellation);

    public async Task<ChatDirectory?> DirectoryAsync(int id, CancellationToken cancellation)
    {
        var me = await FindPersonAsync(id, cancellation);
        if (me is null) return null;

        var people = await ActiveUsers.Where(user => user.Id != id)
            .OrderBy(user => user.LastName).ThenBy(user => user.FirstName).ThenBy(user => user.Id)
            .Select(Person).ToListAsync(cancellation);
        var groups = await db.ChatGroupMembers.Where(member => member.UserId == id)
            .OrderBy(member => member.Group.Name).ThenBy(member => member.GroupId)
            .Select(member => new ChatGroupChoice(member.GroupId, member.Group.Name)).ToListAsync(cancellation);
        return new ChatDirectory(me, people, groups);
    }

    public Task<List<int>> AllAsync(CancellationToken cancellation)
        => ActiveUsers.Select(user => user.Id).ToListAsync(cancellation);

    public Task<List<int>> GroupAsync(int groupId, CancellationToken cancellation)
        => db.ChatGroupMembers.Where(member => member.GroupId == groupId)
            .Join(ActiveUsers, member => member.UserId, user => user.Id, (member, user) => member.UserId)
            .ToListAsync(cancellation);
}

public sealed class ChatUserIdProvider : IUserIdProvider
{
    public static int ReadId(ClaimsPrincipal? principal)
        => int.TryParse(principal?.FindFirstValue("sub"), NumberStyles.None, CultureInfo.InvariantCulture, out var id)
            ? id : 0;

    public static string FormatId(int id) => id.ToString(CultureInfo.InvariantCulture);

    public string? GetUserId(HubConnectionContext connection)
        => ReadId(connection.User) is var id && id > 0 ? FormatId(id) : null;
}
