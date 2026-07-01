namespace ReviewPortalApi.Models.Groups;

public class GroupRequest
{
    public string Name { get; set; }
    public List<int> UsersId { get; set; }
}