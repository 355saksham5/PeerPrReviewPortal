using ReviewPortalApi.Models.Groups;

namespace ReviewPortalApi.Models.Repositories;

public class RepositoryViewModel : RepositoryRequest
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Priority { get; set; }
    public List<GroupInfo> Groups { get; set; }
}