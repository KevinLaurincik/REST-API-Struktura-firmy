using ASP.NET_Core_web_api.Data;
using ASP.NET_Core_web_api.Models.Entities;
using ASP.NET_Core_web_api.Models.Requests;
using ASP.NET_Core_web_api.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Core_web_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CompaniesController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CompanyDto>>> GetAllAsync()
    {
        var items = await dbContext.Companies
            .AsNoTracking()
            .Select(c => new CompanyDto(c.Id, c.Code, c.Name, c.DirectorId))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}", Name = "GetCompanyById")]
    public async Task<ActionResult<CompanyDto>> GetByIdAsync(int id)
    {
        var company = await dbContext.Companies
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CompanyDto(c.Id, c.Code, c.Name, c.DirectorId))
            .FirstOrDefaultAsync();

        return company is null ? NotFound() : Ok(company);
    }

    [HttpPost]
    public async Task<ActionResult<CompanyDto>> CreateAsync(CreateCompanyRequest request)
    {
        var entity = new Company
        {
            Code = request.Code,
            Name = request.Name
        };

        dbContext.Companies.Add(entity);
        await dbContext.SaveChangesAsync();

        var dto = new CompanyDto(entity.Id, entity.Code, entity.Name, entity.DirectorId);
        return CreatedAtRoute("GetCompanyById", new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateCompanyRequest request)
    {
        var entity = await dbContext.Companies.FirstOrDefaultAsync(c => c.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        if (request.DirectorId.HasValue)
        {
            var director = await dbContext.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == request.DirectorId.Value);

            if (director is null)
            {
                return BadRequest("Director not found.");
            }

            if (director.CompanyId != id)
            {
                return BadRequest("Director must belong to the same company.");
            }
        }

        entity.Code = request.Code;
        entity.Name = request.Name;
        entity.DirectorId = request.DirectorId;

        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var entity = await dbContext.Companies.FirstOrDefaultAsync(c => c.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        dbContext.Companies.Remove(entity);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
}