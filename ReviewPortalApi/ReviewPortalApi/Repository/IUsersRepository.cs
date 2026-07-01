using ReviewPortalApi.Models.Users;

namespace ReviewPortalApi.Repository;

public interface IUsersRepository
{
    public Task<List<User>> GetAllUsersAsync();
    public Task<User?> GetUserAsync(int userId);
    public Task<User?> GetUserByUserNameAsync(string userName);
    public Task AddUserAsync(User user);
    public Task UpdateUserAsync(User user);
    public Task<int> GetLeastReviewCountAsync();
    public Task<List<User>> GetUsersByUserIdAsync(List<int> userIds);
    public Task UpdateUsersAsync(List<User> users);
}
