using Microsoft.EntityFrameworkCore;
using ReviewPortalApi.Models.Users;

namespace ReviewPortalApi.Repository;

public class UsersRepository : IUsersRepository
{
    private readonly ApiDbContext _context;

    public UsersRepository(ApiDbContext context)
    {
        this._context = context;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<User?> GetUserAsync(int userId)
    {
        return await _context.Users.FirstOrDefaultAsync(user => user.Id == userId);
    }

    public async Task<User?> GetUserByUserNameAsync(string userName)
    {
        return await _context.Users.FirstOrDefaultAsync(user => user.Username == userName);
    }

    public async Task AddUserAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateUserAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }
    

    public async Task<int> GetLeastReviewCountAsync()
    {
        if (!await _context.Users.AnyAsync())
        {
            return 0;
        }

        return await _context.Users.MinAsync(u => u.TotalReviews);
    }

    public async Task<List<User>> GetUsersByUserIdAsync(List<int> userIds)
    {
        return await _context.Users
            .Where(user => userIds.Contains(user.Id))
            .ToListAsync();
    }

    public async Task UpdateUsersAsync(List<User> users)
    {
        _context.Users.UpdateRange(users);
        await _context.SaveChangesAsync();
    }
}
