using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace WebStore.Web.Chat;

public sealed record ChatMessage(Guid Id, ChatPerson Author, string Mode, string Text);

public interface IChatClient
{
    Task ReceiveMessage(ChatMessage message);
}

[Authorize]
public sealed class ChatHub(ChatAudience audience, TimeProvider clock) : Hub<IChatClient>
{
    public const string Path = "/chatHub";
    public const string DirectoryPath = "/api/chat/recipients";

    public async Task<string?> SendMessage(string? mode, int? targetId, string? text)
    {
        var cancellation = Context.ConnectionAborted;
        var author = await audience.FindPersonAsync(ChatUserIdProvider.ReadId(Context.User), cancellation);
        if (author is null || !long.TryParse(Context.User?.FindFirst("exp")?.Value,
                NumberStyles.None, CultureInfo.InvariantCulture, out var expires)
            || expires <= clock.GetUtcNow().ToUnixTimeSeconds())
        {
            Context.Abort();
            return "Sesja czatu wygasła. Zaloguj się ponownie.";
        }

        var content = text?.Trim();
        if (content is null || content.Length is < 1 or > 1000)
            return "Wpisz od 1 do 1000 znaków.";

        IReadOnlyList<int> recipientIds;
        switch (mode)
        {
            case "all":
                recipientIds = await audience.AllAsync(cancellation);
                break;
            case "person":
                var person = targetId is > 0 ? await audience.FindPersonAsync(targetId.Value, cancellation) : null;
                if (person is null) return "Wybrana osoba jest niedostępna.";
                recipientIds = person.Id == author.Id ? [author.Id] : [author.Id, person.Id];
                break;
            case "group":
                if (targetId is not > 0) return "Wybierz grupę.";
                recipientIds = await audience.GroupAsync(targetId.Value, cancellation);
                if (!recipientIds.Contains(author.Id)) return "Nie masz dostępu do wybranej grupy.";
                break;
            default:
                return "Wybierz sposób wysłania wiadomości.";
        }

        // Bieżące członkostwo pochodzi z bazy. SignalR odnajduje połączenia tych kont, również po ponownym połączeniu.
        await Clients.Users(recipientIds.Select(ChatUserIdProvider.FormatId).ToArray())
            .ReceiveMessage(new ChatMessage(Guid.NewGuid(), author, mode, content));
        return null;
    }
}
