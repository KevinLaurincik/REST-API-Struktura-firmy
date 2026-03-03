namespace ASP.NET_Core_web_api.Models.Entities;

public sealed class Project
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }

    public int DivisionId { get; set; }
    public Division? Division { get; set; }

    public int LeadId { get; set; }
    public Employee? Lead { get; set; }

    public ICollection<Department> Departments { get; set; } = new List<Department>();
}