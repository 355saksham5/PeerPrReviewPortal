using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReviewPortalApi.Business;
using ReviewPortalApi.Extension;
using ReviewPortalApi.Models;

namespace ReviewPortalApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PullRequestsController : ControllerBase
{
    private readonly IPullRequestBal _pullRequestBal;

    public PullRequestsController(IPullRequestBal pullRequestBal)
    {
        _pullRequestBal = pullRequestBal;
    }

    [HttpPost]
    [ProducesResponseType(typeof(PullRequestViewModel), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult<PullRequestViewModel>> AddAsync([FromBody] NewPullRequest newPullRequest)
    {
        try
        {
            var author = User.Identity?.Name ?? string.Empty;
            var pullRequest = await _pullRequestBal.AddAsync(newPullRequest, author);

            return Ok(pullRequest);
        }
        catch (ArgumentException ex)
        {
            return Problem(
                title: "Validation error",
                detail: ex.Message,
                statusCode: (int?)HttpStatusCode.BadRequest,
                instance: HttpContext.Request.Path);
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

    [HttpGet]
    [ProducesResponseType(typeof(List<PullRequestViewModel>), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult<List<PullRequestViewModel>>> GetAsync()
    {
        try
        {
            var pullRequests = await _pullRequestBal.GetAllAsync();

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

    [HttpPut("{id}/status")]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult> UpdateStatusAsync(int id, [FromBody] UpdatePullRequestStatus updatePullRequestStatus)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        try
        {
            await _pullRequestBal.UpdateStatusAsync(id, userId, updatePullRequestStatus.Status);

            return Ok(new { Message = "Pull request status updated successfully." });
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

    [HttpPut("{id}/reviewers")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult> UpdateReviewersAsync(int id, [FromBody] UpdatePullRequestReviewers updatePullRequestReviewers)
    {
        try
        {
            await _pullRequestBal.UpdateReviewersAsync(id, updatePullRequestReviewers.ReviewerId);
            return Ok(new { Message = "Pull request updated successfully." });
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
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid Operation",
                Detail = ex.Message,
                Status = (int?)HttpStatusCode.BadRequest,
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
