using ReviewPortalApi.Models.Users;

namespace ReviewPortalApi.Models;

public class PullRequest
{
    public int Id { get; set; }
    public string Url { get; set; } = string.Empty;
    public string Repository { get; set; } = string.Empty;
    public DateTime AddedDate { get; set; }
    public int AuthorId { get; set; }
    public User? Author { get; set; }
    public List<PullRequestReviewer> Reviewers { get; set; } = [];
}
