using ASP.NET_Core_web_api.Data;
using ASP.NET_Core_web_api.Models.Entities;
using ASP.NET_Core_web_api.Models.Requests;
using ASP.NET_Core_web_api.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Core_web_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ProjectsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProjectDto>>> GetAllAsync()
    {
        var items = await dbContext.Projects
            .AsNoTracking()
            .Select(p => new ProjectDto(p.Id, p.Code, p.Name, p.DivisionId, p.LeadId))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}", Name = "GetProjectById")]
    public async Task<ActionResult<ProjectDto>> GetByIdAsync(int id)
    {
        var project = await dbContext.Projects
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProjectDto(p.Id, p.Code, p.Name, p.DivisionId, p.LeadId))
            .FirstOrDefaultAsync();

        return project is null ? NotFound() : Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectDto>> CreateAsync(CreateProjectRequest request)
    {
        var division = await dbContext.Divisions
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == request.DivisionId);

        if (division is null)
        {
            return NotFound("Division not found.");
        }

        var lead = await dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.LeadId);

        if (lead is null)
        {
            return BadRequest("Project lead not found.");
        }

        if (lead.CompanyId != division.CompanyId)
        {
            return BadRequest("Project lead must belong to the same company.");
        }

        var entity = new Project
        {
            Code = request.Code,
            Name = request.Name,
            DivisionId = request.DivisionId,
            LeadId = request.LeadId
        };

        dbContext.Projects.Add(entity);
        await dbContext.SaveChangesAsync();

        var dto = new ProjectDto(entity.Id, entity.Code, entity.Name, entity.DivisionId, entity.LeadId);
        return CreatedAtRoute("GetProjectById", new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateProjectRequest request)
    {
        var entity = await dbContext.Projects
            .Include(p => p.Division)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (entity is null)
        {
            return NotFound();
        }

        var lead = await dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.LeadId);

        if (lead is null)
        {
            return BadRequest("Project lead not found.");
        }

        if (entity.Division is null || lead.CompanyId != entity.Division.CompanyId)
        {
            return BadRequest("Project lead must belong to the same company.");
        }

        entity.Code = request.Code;
        entity.Name = request.Name;
        entity.LeadId = request.LeadId;

        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var entity = await dbContext.Projects.FirstOrDefaultAsync(p => p.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        dbContext.Projects.Remove(entity);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
}