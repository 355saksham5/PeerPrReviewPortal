using Refit;
using ReviewPortalApi.Models.Authorization;

namespace ReviewPortalApi.Repository;

public interface IGithubClient
{
    [Post("/login/oauth/access_token")]
    Task<AccessTokenResponse?> GenerateAccessTokenAsync([Query] AccessTokenRequestParams accessTokenRequestParams);
}
