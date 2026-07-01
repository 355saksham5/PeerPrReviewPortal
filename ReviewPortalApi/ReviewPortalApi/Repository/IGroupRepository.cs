using ReviewPortalApi.Models;

namespace ReviewPortalApi.Repository;

public interface IGroupRepository
{
    public Task AddGroupAsync(Group group);
    public Task<List<Group>> GetGroupsAsync(List<string> groupNames);
    public Task<List<Group>> GetAllGroupsAsync();
    public Task UpdateGroupAsync(Group group);
    public Task<Group?> GetGroupByIdAsync(int id);
    public Task<List<Group>> GetGroupsByRepositoryAsync(string repoName);
    public Task<bool> DoesGroupExistAsync(string groupName);
    public Task DeleteGroupAsync(Group group);
}
