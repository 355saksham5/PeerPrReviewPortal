using ReviewPortalApi.Models.Repositories;

namespace ReviewPortalApi.Business;

public interface IRepositoriesBal
{
    public Task AddRepositoryAsync(RepositoryRequest repositoryRequest);
    public Task<List<RepositoryViewModel>> GetAllRepositoriesAsync();
    public Task UpdateRepositoryAsync(int repoId, RepositoryRequest updateRepository);
    public Task DeleteRepositoryAsync(int repoId);
}