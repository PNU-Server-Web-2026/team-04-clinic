using System.ComponentModel.DataAnnotations;
using ClinicAppointments.Api.Common.Validation;

namespace ClinicAppointments.Api.Features.Patients;

public record UpdatePatientRequest
{
    [Required]
    [MaxLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; init; } = string.Empty;

    [BirthDate]
    public DateOnly BirthDate { get; init; }

    [MinLength(1)]
    [RegularExpression(@"^\+[1-9][0-9]{1,14}$")]
    public string? Phone { get; init; }

    [StrictEmailAddress]
    public string? Email { get; init; }
}
