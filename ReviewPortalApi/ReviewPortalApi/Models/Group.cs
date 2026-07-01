using ReviewPortalApi.Models.Users;

namespace ReviewPortalApi.Models;

public class Group
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<User> Users { get; set; } = [];
    public List<Repository> Repositories { get; set; } = [];
}
