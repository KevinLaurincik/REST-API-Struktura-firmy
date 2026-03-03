namespace ASP.NET_Core_web_api.Models.Responses;

public sealed record EmployeeDto(
    int Id,
    string Title,
    string FirstName,
    string LastName,
    string Phone,
    string Email,
    int CompanyId);