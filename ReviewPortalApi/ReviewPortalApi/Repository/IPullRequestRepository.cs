using ReviewPortalApi.Models;
using ReviewPortalApi.Models.Users;

namespace ReviewPortalApi.Repository;
public interface IPullRequestRepository
{
    public Task<List<PullRequest>> GetAllPullRequestsAsync();
    public Task AddPullRequestAsync(PullRequest pullRequest, List<User> reviewers);
    public Task<List<PullRequest>> GetAssignedPullRequestsAsync(int userName);
    public Task<List<PullRequest>> GetMyPullRequestsAsync(int userName);
    public Task UpdatePullRequestAsync(PullRequest pullRequest);
    public Task<PullRequest?> GetPullRequestByIdAsync(int id);
}
