using CleanProject.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanProject.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _reportService;

    public ReportsController(IReportService reportService)
    {
        _reportService = reportService;
    }

    [HttpGet("consolidated-area")]
    public async Task<IActionResult> GetAreaConsolidatedReport([FromQuery] int projectId, [FromQuery] int areaOfficeId, [FromQuery] int year)
    {
        try
        {
            var result = await _reportService.GetConsolidatedReportAsync(projectId, areaOfficeId, year);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("consolidated-project")]
    public async Task<IActionResult> GetProjectConsolidatedReport([FromQuery] int projectId, [FromQuery] int year)
    {
        try
        {
            var result = await _reportService.GetProjectConsolidatedReportAsync(projectId, year);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
