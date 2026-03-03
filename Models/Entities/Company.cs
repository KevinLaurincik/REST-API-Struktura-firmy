namespace ASP.NET_Core_web_api.Models.Entities;

public sealed class Company
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }

    public int? DirectorId { get; set; }
    public Employee? Director { get; set; }

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<Division> Divisions { get; set; } = new List<Division>();
}