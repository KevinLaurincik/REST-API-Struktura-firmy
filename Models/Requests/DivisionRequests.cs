using System.ComponentModel.DataAnnotations;

namespace ASP.NET_Core_web_api.Models.Requests;

public sealed class CreateDivisionRequest
{
    [Required, MaxLength(50)]
    public string Code { get; init; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    public int CompanyId { get; init; }

    [Required]
    public int HeadId { get; init; }
}

public sealed class UpdateDivisionRequest
{
    [Required, MaxLength(50)]
    public string Code { get; init; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    public int HeadId { get; init; }
}