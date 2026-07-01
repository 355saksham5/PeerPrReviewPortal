namespace ReviewPortalApi.Models.Users;

public class UserSettings
{
    public UserRoleEnum UserRole { get; set; } = UserRoleEnum.User;
    public ReviewerStatusEnum Status { get; set; } = ReviewerStatusEnum.Active;
}
