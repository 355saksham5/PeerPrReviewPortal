using ReviewPortalApi.Models;
using ReviewPortalApi.Models.Users;

namespace ReviewPortalApi.Business;
public interface IUsersBal
{
    public Task<List<UserViewModel>> GetAllUsersAsync();
    public Task<UserViewModel> GetUserAsync(int userId);
	public Task<List<PullRequestViewModel>> GetAssignedPullRequestsAsync(int userId);
	public Task<List<PullRequestViewModel>> GetMyPullRequestsAsync(int userId);
	public Task UpdateUserAsync(UserSettings userSettings, int userId);
	public Task<List<UserViewModel>> GetLeaderboardAsync();
	public Task UpdateCurrentUserStatusAsync(ReviewerStatusEnum status, int userId);
}
