using Kolokwium1.Exception;
using Kolokwium1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kolokwium1.Controller;

[Route("api/[controller]")]
[ApiController]
public class ProjectController : ControllerBase
{
    private readonly IDbService _dbService;

    public ProjectController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [Route("client={abbreviation}")]
    [HttpGet]

    public async Task<IActionResult> GetById(string abbreviation)
    {
        try
        {
            var getProjectDto = await _dbService.GetProjectAsync(abbreviation);
            return Ok(getProjectDto);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

}