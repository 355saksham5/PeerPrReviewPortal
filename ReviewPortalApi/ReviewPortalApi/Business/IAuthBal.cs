namespace ReviewPortalApi.Business;

public interface IAuthBal
{
    public Task<string> GetAccessTokenAsync(string code);
}