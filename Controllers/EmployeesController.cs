using ASP.NET_Core_web_api.Data;
using ASP.NET_Core_web_api.Models.Entities;
using ASP.NET_Core_web_api.Models.Requests;
using ASP.NET_Core_web_api.Models.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Core_web_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EmployeesController(AppDbContext dbContext) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EmployeeDto>>> GetAllAsync()
    {
        var items = await dbContext.Employees
            .AsNoTracking()
            .Select(e => new EmployeeDto(e.Id, e.Title, e.FirstName, e.LastName, e.Phone, e.Email, e.CompanyId))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:int}", Name = "GetEmployeeById")]
    public async Task<ActionResult<EmployeeDto>> GetByIdAsync(int id)
    {
        var employee = await dbContext.Employees
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new EmployeeDto(e.Id, e.Title, e.FirstName, e.LastName, e.Phone, e.Email, e.CompanyId))
            .FirstOrDefaultAsync();

        return employee is null ? NotFound() : Ok(employee);
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeDto>> CreateAsync(CreateEmployeeRequest request)
    {
        var companyExists = await dbContext.Companies
            .AsNoTracking()
            .AnyAsync(c => c.Id == request.CompanyId);

        if (!companyExists)
        {
            return NotFound("Company not found.");
        }

        var entity = new Employee
        {
            Title = request.Title,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Phone = request.Phone,
            Email = request.Email,
            CompanyId = request.CompanyId
        };

        dbContext.Employees.Add(entity);
        await dbContext.SaveChangesAsync();

        var dto = new EmployeeDto(entity.Id, entity.Title, entity.FirstName, entity.LastName, entity.Phone, entity.Email, entity.CompanyId);
        return CreatedAtRoute("GetEmployeeById", new { id = entity.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, UpdateEmployeeRequest request)
    {
        var entity = await dbContext.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        var companyExists = await dbContext.Companies
            .AsNoTracking()
            .AnyAsync(c => c.Id == request.CompanyId);

        if (!companyExists)
        {
            return NotFound("Company not found.");
        }

        entity.Title = request.Title;
        entity.FirstName = request.FirstName;
        entity.LastName = request.LastName;
        entity.Phone = request.Phone;
        entity.Email = request.Email;
        entity.CompanyId = request.CompanyId;

        await dbContext.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var entity = await dbContext.Employees.FirstOrDefaultAsync(e => e.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        dbContext.Employees.Remove(entity);
        await dbContext.SaveChangesAsync();
        return NoContent();
    }
}