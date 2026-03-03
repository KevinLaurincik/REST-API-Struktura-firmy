using System.ComponentModel.DataAnnotations;

namespace ASP.NET_Core_web_api.Models.Requests;

public sealed class CreateEmployeeRequest
{
    [Required, MaxLength(50)]
    public string Title { get; init; } = string.Empty;

    [Required, MaxLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; init; } = string.Empty;

    [Required, Phone, MaxLength(30)]
    public string Phone { get; init; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; init; } = string.Empty;

    [Required]
    public int CompanyId { get; init; }
}

public sealed class UpdateEmployeeRequest
{
    [Required, MaxLength(50)]
    public string Title { get; init; } = string.Empty;

    [Required, MaxLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; init; } = string.Empty;

    [Required, Phone, MaxLength(30)]
    public string Phone { get; init; } = string.Empty;

    [Required, EmailAddress, MaxLength(200)]
    public string Email { get; init; } = string.Empty;

    [Required]
    public int CompanyId { get; init; }
}