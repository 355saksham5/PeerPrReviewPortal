namespace ReviewPortalApi.Models;

public class JwtOption
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public string Secret { get; set; }
    public double ExpiryInSeconds { get; set; } = 28800;
}
