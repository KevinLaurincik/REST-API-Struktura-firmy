namespace ASP.NET_Core_web_api.Models.Entities;

public sealed class Division
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }

    public int CompanyId { get; set; }
    public Company? Company { get; set; }

    public int HeadId { get; set; }
    public Employee? Head { get; set; }

    public ICollection<Project> Projects { get; set; } = new List<Project>();
}