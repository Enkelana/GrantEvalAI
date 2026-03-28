using System.Security.Claims;
using GrantEvalAI.Application.DTOs.Applications;
using GrantEvalAI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GrantEvalAI.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ApplicationsController : ControllerBase
{
    private readonly IGrantApplicationService _grantApplicationService;

    public ApplicationsController(IGrantApplicationService grantApplicationService)
    {
        _grantApplicationService = grantApplicationService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var (userId, role) = GetCurrentUserContext();
        var applications = await _grantApplicationService.GetAllAsync(userId, role, cancellationToken);
        return Ok(applications);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var (userId, role) = GetCurrentUserContext();
        var application = await _grantApplicationService.GetByIdAsync(id, userId, role, cancellationToken);

        if (application is null)
        {
            return NotFound();
        }

        return Ok(application);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateGrantApplicationDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var (userId, _) = GetCurrentUserContext();
        var application = await _grantApplicationService.CreateAsync(request, userId, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = application.Id }, application);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateGrantApplicationDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var (userId, role) = GetCurrentUserContext();
        var application = await _grantApplicationService.UpdateAsync(id, request, userId, role, cancellationToken);

        if (application is null)
        {
            return NotFound();
        }

        return Ok(application);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var (userId, role) = GetCurrentUserContext();
        var deleted = await _grantApplicationService.DeleteAsync(id, userId, role, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    private (int UserId, string Role) GetCurrentUserContext()
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        if (!int.TryParse(userIdValue, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user context.");
        }

        return (userId, role);
    }
}
