using System.Security.Claims;
using CleanProject.Application.DTOs;
using CleanProject.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanProject.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BudgetsController : ControllerBase
{
    private readonly IBudgetService _budgetService;

    public BudgetsController(IBudgetService budgetService)
    {
        _budgetService = budgetService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrUpdate(BudgetRequest request)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        var result = await _budgetService.CreateOrUpdateAsync(request, userId);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int projectId, [FromQuery] int areaOfficeId, [FromQuery] int ledgerId)
    {
        var result = await _budgetService.GetAsync(projectId, areaOfficeId, ledgerId);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _budgetService.GetAllAsync();
        return Ok(result);
    }

    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] int projectId, [FromQuery] int areaOfficeId, [FromQuery] int ledgerId)
    {
        await _budgetService.DeleteAsync(projectId, areaOfficeId, ledgerId);
        return NoContent();
    }
}
