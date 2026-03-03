using ASP.NET_Core_web_api.Data;
using ASP.NET_Core_web_api.Models.Entities;
using ASP.NET_Core_web_api.Models.Requests;
using ASP.NET_Core_web_api.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Core_web_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DepartmentsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DepartmentDto>>> GetAllAsync()
    {
        var items = await dbContext.Departments
            .AsNoTracking()
            .Select(d => new DepartmentDto(d.Id, d.Code, d.Name, d.ProjectId, d.HeadId))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}", Name = "GetDepartmentById")]
    public async Task<ActionResult<DepartmentDto>> GetByIdAsync(int id)
    {
        var department = await dbContext.Departments
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DepartmentDto(d.Id, d.Code, d.Name, d.ProjectId, d.HeadId))
            .FirstOrDefaultAsync();

        return department is null ? NotFound() : Ok(department);
    }

    [HttpPost]
    public async Task<ActionResult<DepartmentDto>> CreateAsync(CreateDepartmentRequest request)
    {
        var projectInfo = await (
            from p in dbContext.Projects.AsNoTracking()
            join d in dbContext.Divisions.AsNoTracking() on p.DivisionId equals d.Id
            where p.Id == request.ProjectId
            select new { p.Id, CompanyId = d.CompanyId })
            .FirstOrDefaultAsync();

        if (projectInfo is null)
        {
            return NotFound("Project not found.");
        }

        var head = await dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.HeadId);

        if (head is null)
        {
            return BadRequest("Department head not found.");
        }

        if (head.CompanyId != projectInfo.CompanyId)
        {
            return BadRequest("Department head must belong to the same company.");
        }

        var entity = new Department
        {
            Code = request.Code,
            Name = request.Name,
            ProjectId = request.ProjectId,
            HeadId = request.HeadId
        };

        dbContext.Departments.Add(entity);
        await dbContext.SaveChangesAsync();

        var dto = new DepartmentDto(entity.Id, entity.Code, entity.Name, entity.ProjectId, entity.HeadId);
        return CreatedAtRoute("GetDepartmentById", new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateDepartmentRequest request)
    {
        var entity = await dbContext.Departments
            .Include(d => d.Project)
            .ThenInclude(p => p.Division)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (entity is null)
        {
            return NotFound();
        }

        var head = await dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.HeadId);

        if (head is null)
        {
            return BadRequest("Department head not found.");
        }

        if (entity.Project?.Division is null || head.CompanyId != entity.Project.Division.CompanyId)
        {
            return BadRequest("Department head must belong to the same company.");
        }

        entity.Code = request.Code;
        entity.Name = request.Name;
        entity.HeadId = request.HeadId;

        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var entity = await dbContext.Departments.FirstOrDefaultAsync(d => d.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        dbContext.Departments.Remove(entity);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
}