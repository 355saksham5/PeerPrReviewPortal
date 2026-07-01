using ReviewPortalApi.Models;
using ReviewPortalApi.Models.Groups;
using ReviewPortalApi.Repository;

namespace ReviewPortalApi.Business;

public class GroupBal : IGroupBal
{
    private readonly IGroupRepository _groupRepository;
    private readonly IUsersRepository _usersRepository;

    public GroupBal(IGroupRepository groupRepository, IUsersRepository usersRepository)
    {
        _groupRepository = groupRepository;
        _usersRepository = usersRepository;
    }

    public async Task AddGroupAsync(GroupRequest groupRequest)
    {
        if (await _groupRepository.DoesGroupExistAsync(groupRequest.Name))
        {
            throw new InvalidOperationException($"Group name '{groupRequest.Name}' is already in use.");
        }

        var users = await _usersRepository.GetUsersByUserIdAsync(groupRequest.UsersId);

        if (groupRequest.UsersId.Count != users.Count)
        {
            var missingUsers = groupRequest.UsersId.Except(users.Select(u => u.Id));
            throw new InvalidOperationException($"The following users were not found: {string.Join(", ", missingUsers)}");
        }

        var newGroup = new Group
        {
            Name = groupRequest.Name,
            Users = users
        };

        await _groupRepository.AddGroupAsync(newGroup);
    }

    public async Task<List<GroupViewModel>> GetAllGroupsAsync()
    {
        var groups = await _groupRepository.GetAllGroupsAsync();
        return groups.Select(group => new GroupViewModel
        {
            Id = group.Id,
            Name = group.Name,
            Users = group.Users.Select(user => new ReviewerInfo
            {
                Id = user.Id,
                Username = user.Username
            }).ToList()
        }).ToList();
    }

    public async Task UpdateGroupAsync(int groupId, GroupRequest updateGroupRequest)
    {
        var group = await _groupRepository.GetGroupByIdAsync(groupId);

        if (group is null)
        {
            throw new KeyNotFoundException("Group does not exist.");
        }

        var updatedUsers = await _usersRepository.GetUsersByUserIdAsync(updateGroupRequest.UsersId);

        if (updatedUsers.Count != updateGroupRequest.UsersId.Count)
        {
            var missingUsers = updateGroupRequest.UsersId.Except(updatedUsers.Select(u => u.Id));
            throw new InvalidOperationException($"The following users were not found: {string.Join(", ", missingUsers)}");
        }

        group.Name = updateGroupRequest.Name;
        group.Users = updatedUsers;

        await _groupRepository.UpdateGroupAsync(group);
    }

    public async Task DeleteGroupAsync(int groupId)
    {
        var group = await _groupRepository.GetGroupByIdAsync(groupId);

        if (group is null)
        {
            throw new KeyNotFoundException("Group does not exist.");
        }

        await _groupRepository.DeleteGroupAsync(group);
    }
}