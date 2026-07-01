using ReviewPortalApi.Models;
using ReviewPortalApi.Models.Groups;
using ReviewPortalApi.Models.Repositories;
using ReviewPortalApi.Repository;

namespace ReviewPortalApi.Business;

public class RepositoriesBal : IRepositoriesBal
{
    private readonly IRepositoriesRepository _repositoriesRepository;
    private readonly IGroupRepository _groupRepository;

    public RepositoriesBal(IRepositoriesRepository repositoriesRepository, IGroupRepository groupRepository)
    {
        _repositoriesRepository = repositoriesRepository;
        _groupRepository = groupRepository;
    }

    public async Task AddRepositoryAsync(RepositoryRequest repositoryRequest)
    {
        if (await _repositoriesRepository.DoesRepositoryExistAsync(repositoryRequest.Name))
        {
            throw new InvalidOperationException($"Repository name '{repositoryRequest.Name}' is already in use.");
        }

        var groups = await _groupRepository.GetGroupsAsync(repositoryRequest.Groups);

        if (repositoryRequest.Groups.Count != groups.Count)
        {
            var missingGroups = repositoryRequest.Groups.Except(groups.Select(group => group.Name));
            throw new InvalidOperationException($"The following groups were not found: {string.Join(", ", missingGroups)}");
        }

        var repository = new Models.Repository
        {
            Name = repositoryRequest.Name,
            Priority = repositoryRequest.Priority,
            Groups = groups
        };

        await _repositoriesRepository.AddRepositoryAsync(repository);
    }

    public async Task<List<RepositoryViewModel>> GetAllRepositoriesAsync()
    {
        var repositories = await _repositoriesRepository.GetAllRepositoriesAsync();

        return repositories.Select(repo => new RepositoryViewModel
        {
            Id = repo.Id,
            Name = repo.Name,
            Priority = repo.Priority,
            Groups = repo.Groups.Select(group => new GroupInfo
            {
                Id = group.Id,
                Name = group.Name,
            }).ToList()
        }).ToList();
    }

    public async Task UpdateRepositoryAsync(int repoId, RepositoryRequest updateRepository)
    {
        var repository = await _repositoriesRepository.GetRepositoryByIdAsync(repoId);

        if (repository is null)
        {
            throw new KeyNotFoundException("Repository does not exist.");
        }

        var updatedGroups = await _groupRepository.GetGroupsAsync(updateRepository.Groups);

        if (updatedGroups.Count != updateRepository.Groups.Count)
        {
            var missingGroups = updateRepository.Groups.Except(updatedGroups.Select(group => group.Name));
            throw new InvalidOperationException($"The following groups were not found: {string.Join(", ", missingGroups)}");
        }

        repository.Name = updateRepository.Name;
        repository.Priority = updateRepository.Priority;
        repository.Groups = updatedGroups;

        await _repositoriesRepository.UpdateRepositoryAsync(repository);
    }

    public async Task DeleteRepositoryAsync(int repoId)
    {
        var repository = await _repositoriesRepository.GetRepositoryByIdAsync(repoId);

        if (repository is null)
        {
            throw new KeyNotFoundException("Repository does not exist.");
        }

        await _repositoriesRepository.DeleteRepositoryAsync(repository);
    }
}
