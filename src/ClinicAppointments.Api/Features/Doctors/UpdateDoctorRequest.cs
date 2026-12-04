using System.ComponentModel.DataAnnotations;
using ClinicAppointments.Api.Common.Validation;

namespace ClinicAppointments.Api.Features.Doctors;

public record UpdateDoctorRequest
{
    [Required]
    [MaxLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; init; } = string.Empty;

    [StrictEmailAddress]
    public string? Email { get; init; }

    public string? Phone { get; init; }

    [Required]
    [MaxLength(20)]
    public string LicenseNumber { get; init; } = string.Empty;

    [Range(0, 60)]
    public int ExperienceYears { get; init; }
}
