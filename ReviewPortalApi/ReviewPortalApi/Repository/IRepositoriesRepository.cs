namespace ReviewPortalApi.Repository;

public interface IRepositoriesRepository
{
    public Task AddRepositoryAsync(Models.Repository repository);
    public Task<List<Models.Repository>> GetAllRepositoriesAsync();
    public Task<Models.Repository?> GetRepositoryByIdAsync(int id);
    public Task UpdateRepositoryAsync(Models.Repository repository);
    public Task<bool> DoesRepositoryExistAsync(string repositoryName);
    public Task DeleteRepositoryAsync(Models.Repository repository);
    public Task<int> GetRepositoryPriorityAsync(string repoName);
}
