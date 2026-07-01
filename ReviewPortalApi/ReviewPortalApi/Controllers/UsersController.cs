using Microsoft.AspNetCore.Mvc;
using ReviewPortalApi.Business;
using ReviewPortalApi.Extension;
using ReviewPortalApi.Models;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using ProblemDetails = Microsoft.AspNetCore.Mvc.ProblemDetails;
using ReviewPortalApi.Models.Users;

namespace ReviewPortalApi.Controllers;

[ApiController]
[Authorize]
[Route("api/user")]
public class UsersController : ControllerBase
{
    private readonly IUsersBal _usersBal;

    public UsersController(IUsersBal usersBal)
    {
        _usersBal = usersBal;
    }

    [HttpGet]
    [ProducesResponseType(typeof(UserViewModel), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult<UserViewModel>> GetDetailsAsync()
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        try
        {
            var user = await _usersBal.GetUserAsync(userId);
            return Ok(user);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Not Found",
                Detail = ex.Message,
                Status = (int?)HttpStatusCode.NotFound,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception)
        {
            return Problem(
                title: "An error occurred",
                detail: "Error occurred while processing your request.",
                statusCode: (int?)HttpStatusCode.InternalServerError,
                instance: HttpContext.Request.Path);
        }
    }

    [HttpGet("assigned-pull-requests")]
    [ProducesResponseType(typeof(List<PullRequestViewModel>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult<List<PullRequestViewModel>>> GetAssignedPullRequestsAsync()
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        try
        {
            var pullRequests = await _usersBal.GetAssignedPullRequestsAsync(userId);
            return Ok(pullRequests);
        }
        catch (Exception)
        {
            return Problem(
                title: "An error occurred",
                detail: "Error occurred while processing your request.",
                statusCode: (int?)HttpStatusCode.InternalServerError,
                instance: HttpContext.Request.Path);
        }
    }

    [HttpGet("my-pull-requests")]
    [ProducesResponseType(typeof(List<PullRequestViewModel>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult<List<PullRequestViewModel>>> GetMyPullRequestsAsync()
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        try
        {
            var pullRequests = await _usersBal.GetMyPullRequestsAsync(userId);
            return Ok(pullRequests);
        }
        catch (Exception)
        {
            return Problem(
                title: "An error occurred",
                detail: "Error occurred while processing your request.",
                statusCode: (int?)HttpStatusCode.InternalServerError,
                instance: HttpContext.Request.Path);
        }
    }

    [HttpGet("leaderboard")]
    [ProducesResponseType(typeof(List<UserViewModel>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult<List<UserViewModel>>> GetLeaderboardAsync()
    {
        try
        {
            var users = await _usersBal.GetLeaderboardAsync();
            return Ok(users);
        }
        catch (Exception)
        {
            return Problem(
                title: "An error occurred",
                detail: "Error occurred while processing your request.",
                statusCode: (int?)HttpStatusCode.InternalServerError,
                instance: HttpContext.Request.Path);
        }
    }

    [HttpPut("status")]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult> UpdateCurrentUserStatusAsync([FromBody] UpdateUserStatusRequest request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        try
        {
            await _usersBal.UpdateCurrentUserStatusAsync(request.Status, userId);
            return Ok(new { Message = "User status updated successfully." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Not Found",
                Detail = ex.Message,
                Status = (int?)HttpStatusCode.NotFound,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception)
        {
            return Problem(
                title: "An error occurred",
                detail: "Error occurred while processing your request.",
                statusCode: (int?)HttpStatusCode.InternalServerError,
                instance: HttpContext.Request.Path);
        }
    }

    [HttpGet("/api/users")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(UserViewModel), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult<List<UserViewModel>>> GetAllUsersAsync()
    {
        try
        {
            var users = await _usersBal.GetAllUsersAsync();
            return Ok(users);
        }
        catch (Exception)
        {
            return Problem(
                title: "An error occurred",
                detail: "Error occurred while processing your request.",
                statusCode: (int?)HttpStatusCode.InternalServerError,
                instance: HttpContext.Request.Path);
        }
    }

    [HttpPut("/api/users/{userId}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult> UpdateUserAsync([FromBody] UserSettings userSettings, int userId)
    {
        try
        {
            await _usersBal.UpdateUserAsync(userSettings, userId);
            return Ok(new { Message = "User updated successfully." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Not Found",
                Detail = ex.Message,
                Status = (int?)HttpStatusCode.NotFound,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception)
        {
            return Problem(
                title: "An error occurred",
                detail: "Error occurred while processing your request.",
                statusCode: (int?)HttpStatusCode.InternalServerError,
                instance: HttpContext.Request.Path);
        }
    }
}
