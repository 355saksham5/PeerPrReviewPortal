namespace ReviewPortalApi.Models;

public class PullRequestViewModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public ReviewerInfo Author { get; set; }
    public string Url { get; set; }
    public string Repository { get; set; }
    public string Status { get; set; }
    public DateTime AddedDate { get; set; }
    public List<ReviewerInfo> Reviewers { get; set; }
}
