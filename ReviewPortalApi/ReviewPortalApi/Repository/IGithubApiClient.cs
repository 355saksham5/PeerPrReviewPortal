using Refit;
using ReviewPortalApi.Models;

namespace ReviewPortalApi.Repository;

public interface IGithubApiClient
{
    [Get("/user")]
    Task<GitUser> GetUserAsync([Authorize] string accessToken);

    [Get("/user")]
    Task<GitUser> GetUserAsync();
}
