namespace ASP.NET_Core_web_api.Models.Responses;

public sealed record ProjectDto(int Id, string Code, string Name, int DivisionId, int LeadId);