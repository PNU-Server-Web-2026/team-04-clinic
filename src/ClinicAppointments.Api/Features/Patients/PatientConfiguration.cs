using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicAppointments.Api.Features.Patients;

/// <summary>
/// Налаштування збереження пацієнтів у базі даних.
/// </summary>
public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public const int NameMaxLength = 100;

    public const int PhoneMaxLength = 16;

    public const int EmailMaxLength = 256;

    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.HasKey(patient => patient.Id);

        builder.Property(patient => patient.FirstName)
            .IsRequired()
            .HasMaxLength(NameMaxLength);

        builder.Property(patient => patient.LastName)
            .IsRequired()
            .HasMaxLength(NameMaxLength);

        builder.Property(patient => patient.BirthDate)
            .IsRequired();

        builder.Property(patient => patient.Phone)
            .IsRequired(false)
            .HasMaxLength(PhoneMaxLength);

        builder.Property(patient => patient.Email)
            .IsRequired(false)
            .HasMaxLength(EmailMaxLength);

        builder.HasIndex(patient => patient.Email)
            .IsUnique();

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_Patients_Phone_E164",
                "\"Phone\" ~ '^\\+[1-9][0-9]{1,14}$'");
        });
    }
}
