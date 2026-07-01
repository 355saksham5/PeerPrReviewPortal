using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ReviewPortalApi.Models;
using ReviewPortalApi.Repository;

namespace TestMongo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MongoHealthController : ControllerBase
{
    private readonly MongoDbContext _context;
    private readonly MongoDbSettings _mongoSettings;

    public MongoHealthController(MongoDbContext context, IOptions<MongoDbSettings> mongoSettings)
    {
        _context = context;
        _mongoSettings = mongoSettings.Value;
    }

    [HttpGet]
    public async Task<IActionResult> GetAsync()
    {
        var canConnect = await _context.Database.CanConnectAsync();
        var userCount = canConnect ? await _context.Users.CountAsync() : 0;

        return Ok(new
        {
            connected = canConnect,
            database = _mongoSettings.DatabaseName,
            userCount
        });
    }
}
