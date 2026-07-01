using ReviewPortalApi.Models;

namespace ReviewPortalApi.Business;

public interface IPullRequestBal
{
    public Task<PullRequestViewModel> AddAsync(NewPullRequest newPullRequest, string authorName);
    public Task<List<PullRequestViewModel>> GetAllAsync();
    public Task UpdateStatusAsync(int pullRequestId, int userId, ReviewStatusEnum status);
    public Task UpdateReviewersAsync(int pullRequestId, List<int> reviewersId);
}
