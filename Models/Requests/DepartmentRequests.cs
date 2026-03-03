using System.ComponentModel.DataAnnotations;

namespace ASP.NET_Core_web_api.Models.Requests;

public sealed class CreateDepartmentRequest
{
    [Required, MaxLength(50)]
    public string Code { get; init; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    public int ProjectId { get; init; }

    [Required]
    public int HeadId { get; init; }
}

public sealed class UpdateDepartmentRequest
{
    [Required, MaxLength(50)]
    public string Code { get; init; } = string.Empty;

    [Required, MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    [Required]
    public int HeadId { get; init; }
}