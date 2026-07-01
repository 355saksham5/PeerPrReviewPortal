using System.ComponentModel.DataAnnotations;

namespace ReviewPortalApi.Models.Authorization;

public class AuthCode
{
    [Required]
    public string Code { get; set; } = string.Empty;
}
