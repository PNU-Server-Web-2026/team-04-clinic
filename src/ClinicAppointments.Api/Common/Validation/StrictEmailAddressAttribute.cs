using System.ComponentModel.DataAnnotations;
using System.Net.Mail;

namespace ClinicAppointments.Api.Common.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class StrictEmailAddressAttribute : ValidationAttribute
{
    public StrictEmailAddressAttribute()
        : base("The {0} field is not a valid e-mail address.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        if (value is not string email ||
            string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        return MailAddress.TryCreate(email, out var address)
            && string.Equals(
                email,
                address.Address,
                StringComparison.Ordinal);
    }
}
