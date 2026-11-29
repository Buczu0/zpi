namespace WebStore.Model.DataModels;

public class ChatGroupMember
{
    public int GroupId { get; set; }
    public ChatGroup Group { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
