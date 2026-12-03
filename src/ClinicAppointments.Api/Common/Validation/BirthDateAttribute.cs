using System.ComponentModel.DataAnnotations;

namespace ClinicAppointments.Api.Common.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class BirthDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        if (value is not DateOnly birthDate)
        {
            return new ValidationResult("A valid birth date is required.");
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (birthDate > today)
        {
            return new ValidationResult("Birth date cannot be in the future.");
        }

        var age = today.Year - birthDate.Year;

        if (birthDate.AddYears(age) > today)
        {
            age--;
        }

        if (age > 120)
        {
            return new ValidationResult("Age cannot exceed 120 years.");
        }

        return ValidationResult.Success;
    }
}
