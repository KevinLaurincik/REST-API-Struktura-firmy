namespace ASP.NET_Core_web_api.Models.Responses;

public sealed record DepartmentDto(int Id, string Code, string Name, int ProjectId, int HeadId);