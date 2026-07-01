using Microsoft.EntityFrameworkCore;

namespace ReviewPortalApi.Repository;

public class RepositoriesRepository : IRepositoriesRepository
{
    private readonly ApiDbContext _context;

    public RepositoriesRepository(ApiDbContext dbContext)
    {
        _context = dbContext;
    }

    public async Task AddRepositoryAsync(Models.Repository repository)
    {
        await _context.Repositories.AddAsync(repository);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Models.Repository>> GetAllRepositoriesAsync()
    {
        return await _context.Repositories
            .Include(repository => repository.Groups)
            .ToListAsync();
    }

    public async Task<Models.Repository?> GetRepositoryByIdAsync(int id)
    {
        return await _context.Repositories
            .Include(repository => repository.Groups)
            .FirstOrDefaultAsync(repository => repository.Id == id);
    }

    public async Task UpdateRepositoryAsync(Models.Repository repository)
    {
        _context.Repositories.Update(repository);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DoesRepositoryExistAsync(string repositoryName)
    {
        return await _context.Repositories
            .AnyAsync(repository => repository.Name == repositoryName);
    }

    public async Task DeleteRepositoryAsync(Models.Repository repository)
    {
        _context.Repositories.Remove(repository);
        await _context.SaveChangesAsync();
    }

    public async Task<int> GetRepositoryPriorityAsync(string repoName)
    {
        return await _context.Repositories
            .Where(repo => repo.Name == repoName)
            .Select(repo => repo.Priority)
            .FirstOrDefaultAsync();
    }
}
