using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReviewPortalApi.Business;
using ReviewPortalApi.Models.Repositories;

namespace ReviewPortalApi.Controllers;

[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class RepositoriesController : ControllerBase
{
    private readonly IRepositoriesBal _repositoriesBal;

    public RepositoriesController(IRepositoriesBal repositoriesBal)
    {
        _repositoriesBal = repositoriesBal;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<IActionResult> AddRepository([FromBody] RepositoryRequest repositoryRequest)
    {
        try
        {
            await _repositoriesBal.AddRepositoryAsync(repositoryRequest);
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
    [ProducesResponseType(typeof(RepositoryViewModel), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 500)]
    public async Task<ActionResult<List<RepositoryViewModel>>> GetAllRepositories()
    {
        try
        {
            return await _repositoriesBal.GetAllRepositoriesAsync();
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
    public async Task<ActionResult> UpdateRepositoryAsync(int id, [FromBody] RepositoryRequest updateRepository)
    {
        try
        {
            await _repositoriesBal.UpdateRepositoryAsync(id, updateRepository);
            return Ok(new
            {
                Status = true,
                Message = "Updated successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Repository Not Found",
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
    public async Task<ActionResult> DeleteRepositoryAsync(int id)
    {
        try
        {
            await _repositoriesBal.DeleteRepositoryAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Repository Not Found",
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
