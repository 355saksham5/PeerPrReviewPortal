namespace ReviewPortalApi.Models.Repositories;

public class RepositoryRequest
{
    public string Name { get; set; }
    public int Priority { get; set; }
    public List<string> Groups { get; set; }
}
