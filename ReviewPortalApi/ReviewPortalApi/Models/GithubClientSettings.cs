namespace ReviewPortalApi.Models;

public class GithubClientSettings : HttpClientSettings
{
    public const string GithubAppClientSettings = "GithubAppClientSettings";
    public const string GithubApiClientSettings = "GithubApiClientSettings";

    public string ClientId { get; set; }
    public string ClientSecret { get; set; }
}
