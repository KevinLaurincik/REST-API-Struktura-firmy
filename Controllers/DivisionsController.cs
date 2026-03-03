using ASP.NET_Core_web_api.Data;
using ASP.NET_Core_web_api.Models.Entities;
using ASP.NET_Core_web_api.Models.Requests;
using ASP.NET_Core_web_api.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Core_web_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DivisionsController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DivisionDto>>> GetAllAsync()
    {
        var items = await dbContext.Divisions
            .AsNoTracking()
            .Select(d => new DivisionDto(d.Id, d.Code, d.Name, d.CompanyId, d.HeadId))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}", Name = "GetDivisionById")]
    public async Task<ActionResult<DivisionDto>> GetByIdAsync(int id)
    {
        var division = await dbContext.Divisions
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DivisionDto(d.Id, d.Code, d.Name, d.CompanyId, d.HeadId))
            .FirstOrDefaultAsync();

        return division is null ? NotFound() : Ok(division);
    }

    [HttpPost]
    public async Task<ActionResult<DivisionDto>> CreateAsync(CreateDivisionRequest request)
    {
        var companyExists = await dbContext.Companies
            .AsNoTracking()
            .AnyAsync(c => c.Id == request.CompanyId);

        if (!companyExists)
        {
            return NotFound("Company not found.");
        }

        var head = await dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.HeadId);

        if (head is null)
        {
            return BadRequest("Division head not found.");
        }

        if (head.CompanyId != request.CompanyId)
        {
            return BadRequest("Division head must belong to the same company.");
        }

        var entity = new Division
        {
            Code = request.Code,
            Name = request.Name,
            CompanyId = request.CompanyId,
            HeadId = request.HeadId
        };

        dbContext.Divisions.Add(entity);
        await dbContext.SaveChangesAsync();

        var dto = new DivisionDto(entity.Id, entity.Code, entity.Name, entity.CompanyId, entity.HeadId);
        return CreatedAtRoute("GetDivisionById", new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateDivisionRequest request)
    {
        var entity = await dbContext.Divisions.FirstOrDefaultAsync(d => d.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        var head = await dbContext.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == request.HeadId);

        if (head is null)
        {
            return BadRequest("Division head not found.");
        }

        if (head.CompanyId != entity.CompanyId)
        {
            return BadRequest("Division head must belong to the same company.");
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
        var entity = await dbContext.Divisions.FirstOrDefaultAsync(d => d.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        dbContext.Divisions.Remove(entity);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
}