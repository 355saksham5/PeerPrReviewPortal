using System.ComponentModel.DataAnnotations;

namespace ReviewPortalApi.Models.Users;

public class UpdateUserStatusRequest
{
    [Required]
    public ReviewerStatusEnum Status { get; set; }
}
