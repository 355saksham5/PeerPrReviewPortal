using Microsoft.AspNetCore.Mvc;
using ReviewPortalApi.Business;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using ReviewPortalApi.Models.Groups;

namespace ReviewPortalApi.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]
public class GroupsController : ControllerBase
{
    private readonly IGroupBal _groupBal;

    public GroupsController(IGroupBal groupBal)
    {
        _groupBal = groupBal;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult> AddAsync([FromBody] GroupRequest groupRequest)
    {
        try
        {
            await _groupBal.AddGroupAsync(groupRequest);

            return Ok(new
            {
                Status = true,
                Message = "Created"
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
                title: "Some Error Occured",
                detail: "Error occurred while processing your request.",
                statusCode: (int?)HttpStatusCode.InternalServerError,
                instance: HttpContext.Request.Path);
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(GroupViewModel), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult<List<GroupViewModel>>> GetDetailsAsync()
    {
        try
        {
            return await _groupBal.GetAllGroupsAsync();
        }
        catch (Exception)
        {
            return Problem(
                title: "Some Error Occured",
                detail: "Error occurred while processing your request.",
                statusCode: (int?)HttpStatusCode.InternalServerError,
                instance: HttpContext.Request.Path);
        }
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(200)]
    public async Task<ActionResult> UpdateGroupAsync(int id, [FromBody] GroupRequest updateGroup)
    {
        try
        {
            await _groupBal.UpdateGroupAsync(id, updateGroup);
            return Ok(new
            {
                Status = true,
                Message = "Updated Successfully"
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Group Not Found",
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
                title: "Some Error Occured",
                detail: "Error occurred while processing your request.",
                statusCode: (int?)HttpStatusCode.InternalServerError,
                instance: HttpContext.Request.Path);
        }
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult> DeleteGroupAsync(int id)
    {
        try
        {
            await _groupBal.DeleteGroupAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Group Not Found",
                Detail = ex.Message,
                Status = (int?)HttpStatusCode.NotFound,
                Instance = HttpContext.Request.Path
            });
        }
        catch (Exception)
        {
            return Problem(
                title: "Some Error Occured",
                detail: "Error occurred while processing your request.",
                statusCode: (int?)HttpStatusCode.InternalServerError,
                instance: HttpContext.Request.Path);
        }
    }
}
