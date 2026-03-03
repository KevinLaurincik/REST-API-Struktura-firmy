using System.ComponentModel.DataAnnotations;

namespace ASP.NET_Core_web_api.Models.Requests;

public sealed class CreateProjectRequest
{
    [Required, MaxLength(50)]
    public string Code { get; init; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    public int DivisionId { get; init; }

    [Required]
    public int LeadId { get; init; }
}

public sealed class UpdateProjectRequest
{
    [Required, MaxLength(50)]
    public string Code { get; init; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    public int LeadId { get; init; }
}