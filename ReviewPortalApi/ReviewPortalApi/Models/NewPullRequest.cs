using System.ComponentModel.DataAnnotations;

namespace ReviewPortalApi.Models;

public class NewPullRequest
{
    [Required]
    [Url]
    public string Url { get; set; } = string.Empty;
}
