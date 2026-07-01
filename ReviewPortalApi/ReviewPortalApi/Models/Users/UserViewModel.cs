using ReviewPortalApi.Models.Groups;

namespace ReviewPortalApi.Models.Users;

public class UserViewModel
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
    public int TotalReviews { get; set; }
    public List<GroupInfo> GroupInfo { get; set; } = [];
}