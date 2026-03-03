namespace ASP.NET_Core_web_api.Models.Responses;

public sealed record CompanyDto(int Id, string Code, string Name, int? DirectorId);