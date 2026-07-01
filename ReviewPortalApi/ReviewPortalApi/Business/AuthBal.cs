using Microsoft.Extensions.Options;
using ReviewPortalApi.Models;
using ReviewPortalApi.Models.Authorization;
using ReviewPortalApi.Models.Users;
using ReviewPortalApi.Repository;
using ReviewPortalApi.Utils;

namespace ReviewPortalApi.Business;

public class AuthBal : IAuthBal
{
    private readonly IGithubApiClient _githubApiClient;
    private readonly IUsersRepository _usersRepository;
    private readonly IGithubClient _githubClient;
    private readonly GithubClientSettings _githubClientSettings;
    private readonly JwtOption _jwtOption;

    public AuthBal(
        IGithubApiClient githubApiClient,
        IOptions<GithubClientSettings> settings,
        IOptions<JwtOption> jwtOption,
        IUsersRepository usersRepository,
        IGithubClient githubClient)
    {
        _githubApiClient = githubApiClient;
        _githubClient = githubClient;
        _githubClientSettings = settings.Value;
        _jwtOption = jwtOption.Value;
        _usersRepository = usersRepository;
    }

    public async Task<string> GetAccessTokenAsync(string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        var accessTokenRequest = new AccessTokenRequestParams
        {
            ClientId = _githubClientSettings.ClientId,
            ClientSecret = _githubClientSettings.ClientSecret,
            Code = code
        };

        var accessTokenResponse = await _githubClient.GenerateAccessTokenAsync(accessTokenRequest);

        if (string.IsNullOrWhiteSpace(accessTokenResponse?.AccessToken))
        {
            throw new UnauthorizedAccessException("Github access token not found");
        }

        return await HandleAccessTokenResponseAsync(accessTokenResponse);
    }

    private async Task<string> HandleAccessTokenResponseAsync(AccessTokenResponse accessTokenResponse)
    {
        var gitUser = await _githubApiClient.GetUserAsync(accessTokenResponse.AccessToken);
        var user = await AddNewUserAsync(gitUser);
        return JwtManager.GenerateToken(user, _jwtOption);
    }

    private async Task<User> AddNewUserAsync(GitUser gitUser)
    {
        var user = await _usersRepository.GetUserByUserNameAsync(gitUser.Login);
        if (user is not null)
        {
            return user;
        }

        user = new User
        {
            Username = gitUser.Login,
            Id = gitUser.Id,
            UserRole = UserRoleEnum.User,
            TotalReviews = await _usersRepository.GetLeastReviewCountAsync()
        };

        await _usersRepository.AddUserAsync(user);
        return user;
    }
}
