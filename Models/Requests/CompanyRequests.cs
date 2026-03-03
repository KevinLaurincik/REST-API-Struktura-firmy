using System.ComponentModel.DataAnnotations;

namespace ASP.NET_Core_web_api.Models.Requests;

public sealed class CreateCompanyRequest
{
    [Required, MaxLength(50)]
    public string Code { get; init; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; init; } = string.Empty;
}

public sealed class UpdateCompanyRequest
{
    [Required, MaxLength(50)]
    public string Code { get; init; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    public int? DirectorId { get; init; }
}