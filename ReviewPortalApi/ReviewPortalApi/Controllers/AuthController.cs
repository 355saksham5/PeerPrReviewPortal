using Microsoft.AspNetCore.Mvc;
using ReviewPortalApi.Business;
using ReviewPortalApi.Models;
using ReviewPortalApi.Models.Authorization;

namespace ReviewPortalApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthBal _authBusiness;

    public AuthController(IAuthBal authBusiness)
    {
        _authBusiness = authBusiness;
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync([FromBody] AuthCode code)
    {
        try
        {
            var response = await _authBusiness.GetAccessTokenAsync(code.Code);
            return Ok(new TokenResponse
            {
                Token = response
            });
        }
        catch (Exception)
        {
            return Unauthorized();
        }
    }
}