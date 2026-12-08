
using AgileFlow.Application.DTOs;
using AgileFlow.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgileFlow.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProjectController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    private Guid GetCurrentUserId()
    {
        return Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );
    }

    [HttpPost]
    public async Task<IActionResult> CreateProject(
        [FromBody] CreateProjectDto dto)
    {
        try
        {
            var creatorId = GetCurrentUserId();

            var result = await _projectService.CreateProjectAsync(
                dto,
                creatorId);

            return CreatedAtAction(
                nameof(GetProjectById),
                new { id = result.Id },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetProjectById(Guid id)
    {
        var userId = GetCurrentUserId();

        var project = await _projectService.GetProjectByIdAsync(
            id,
            userId);

        if (project == null)
            return NotFound(new { message = "Project not found." });

        return Ok(project);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProjects()
    {
        var userId = GetCurrentUserId();

        var projects = await _projectService.GetAllProjectsAsync(userId);

        return Ok(projects);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateProject(
        Guid id,
        [FromBody] CreateProjectDto dto)
    {
        try
        {
            var userId = GetCurrentUserId();

            var updated = await _projectService.UpdateProjectAsync(
                id,
                dto,
                userId);

            if (!updated)
                return NotFound(new
                {
                    message = "Project not found or access denied."
                });

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteProject(Guid id)
    {
        var userId = GetCurrentUserId();

        var deleted = await _projectService.DeleteProjectAsync(
            id,
            userId);

        if (!deleted)
            return NotFound(new
            {
                message = "Project not found or access denied."
            });

        return NoContent();
    }
}
