namespace ReviewPortalApi.Models.Groups;

public class GroupViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<ReviewerInfo> Users { get; set; }
}