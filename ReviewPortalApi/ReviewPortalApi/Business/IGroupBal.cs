using ReviewPortalApi.Models.Groups;

namespace ReviewPortalApi.Business;

public interface IGroupBal
{
    public Task AddGroupAsync(GroupRequest groupRequest);
    public Task<List<GroupViewModel>> GetAllGroupsAsync();
    public Task UpdateGroupAsync(int groupId, GroupRequest updateGroupRequest);
    public Task DeleteGroupAsync(int groupId);
}