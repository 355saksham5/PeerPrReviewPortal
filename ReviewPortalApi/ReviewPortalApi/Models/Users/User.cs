namespace ReviewPortalApi.Models.Users;

public class User : UserSettings
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public int TotalReviews { get; set; }
    public DateTime LastAssigned { get; set; } = DateTime.MinValue;
    public List<PullRequest> MyPullRequests { get; set; } = [];
    public List<PullRequestReviewer> AssignedReviews { get; set; } = [];
    public List<Group> Groups { get; set; } = [];
}