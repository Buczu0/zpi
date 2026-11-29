namespace WebStore.Model.DataModels;

public class ChatGroup
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public ICollection<ChatGroupMember> Members { get; set; } = new List<ChatGroupMember>();
}
