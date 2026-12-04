namespace ClinicAppointments.Api.Features.Patients;

/// <summary>
/// Пацієнт клініки.
/// </summary>
public class Patient
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public DateOnly BirthDate { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }
}
