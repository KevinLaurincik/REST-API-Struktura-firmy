namespace ASP.NET_Core_web_api.Models.Entities;

public sealed class Department
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }

    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    public int HeadId { get; set; }
    public Employee? Head { get; set; }
}