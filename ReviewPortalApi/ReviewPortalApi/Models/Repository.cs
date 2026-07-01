namespace ReviewPortalApi.Models;

public class Repository
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Priority { get; set; }
    public List<Group> Groups { get; set; } = [];
}
