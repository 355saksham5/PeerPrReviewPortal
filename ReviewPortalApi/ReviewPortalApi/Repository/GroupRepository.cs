using Microsoft.EntityFrameworkCore;
using ReviewPortalApi.Models;

namespace ReviewPortalApi.Repository;

public class GroupRepository : IGroupRepository
{
    private readonly ApiDbContext _context;

    public GroupRepository(ApiDbContext context)
    {
        _context = context;
    }

    public async Task AddGroupAsync(Group group)
    {
        await _context.Groups.AddAsync(group);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Group>> GetGroupsAsync(List<string> groupNames)
    {
        return await _context.Groups
            .Where(group => groupNames.Contains(group.Name))
            .ToListAsync();
    }

    public async Task<List<Group>> GetAllGroupsAsync()
    {
        return await _context.Groups
            .Include(group => group.Users)
            .Include(group => group.Repositories)
            .ToListAsync();
    }

    public async Task UpdateGroupAsync(Group group)
    {
        _context.Groups.Update(group);
        await _context.SaveChangesAsync();
    }

    public async Task<Group?> GetGroupByIdAsync(int id)
    {
        return await _context.Groups
            .Include(group => group.Users)
            .FirstOrDefaultAsync(group => group.Id == id);
    }

    public async Task<bool> DoesGroupExistAsync(string groupName)
    {
        return await _context.Groups
            .AnyAsync(group => group.Name == groupName);
    }

    public async Task DeleteGroupAsync(Group group)
    {
        _context.Groups.Remove(group);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Group>> GetGroupsByRepositoryAsync(string repositoryName)
    {
        return await _context.Groups
            .Include(group => group.Users)
            .Where(group => group.Repositories.Any(repo => repo.Name == repositoryName))
            .ToListAsync();
    }
}
