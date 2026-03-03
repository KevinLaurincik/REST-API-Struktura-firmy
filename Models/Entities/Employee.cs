namespace ASP.NET_Core_web_api.Models.Entities;

public sealed class Employee
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }

    public int CompanyId { get; set; }
    public Company? Company { get; set; }
}