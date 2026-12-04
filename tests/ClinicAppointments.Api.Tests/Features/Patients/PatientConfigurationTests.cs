using ClinicAppointments.Api.Data;
using ClinicAppointments.Api.Features.Patients;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace ClinicAppointments.Api.Tests.Features.Patients;

public class PatientConfigurationTests
{
    [Fact]
    public void Patient_IsConfiguredForPersistence()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=clinic_model_test;Username=test;Password=test")
            .Options;

        using var context = new AppDbContext(options);
        var model = context.GetService<IDesignTimeModel>().Model;
        var entity = model.FindEntityType(typeof(Patient));

        Assert.NotNull(entity);
        Assert.Equal("Patients", entity.GetTableName());

        var firstName = entity.FindProperty(nameof(Patient.FirstName));
        Assert.NotNull(firstName);
        Assert.False(firstName.IsNullable);
        Assert.Equal(PatientConfiguration.NameMaxLength, firstName.GetMaxLength());

        var lastName = entity.FindProperty(nameof(Patient.LastName));
        Assert.NotNull(lastName);
        Assert.False(lastName.IsNullable);
        Assert.Equal(PatientConfiguration.NameMaxLength, lastName.GetMaxLength());

        var birthDate = entity.FindProperty(nameof(Patient.BirthDate));
        Assert.NotNull(birthDate);
        Assert.False(birthDate.IsNullable);
        Assert.Equal(typeof(DateOnly), birthDate.ClrType);
        Assert.Equal("date", birthDate.GetRelationalTypeMapping().StoreType);

        var phone = entity.FindProperty(nameof(Patient.Phone));
        Assert.NotNull(phone);
        Assert.True(phone.IsNullable);
        Assert.Equal(PatientConfiguration.PhoneMaxLength, phone.GetMaxLength());

        var email = entity.FindProperty(nameof(Patient.Email));
        Assert.NotNull(email);
        Assert.True(email.IsNullable);
        Assert.Equal(PatientConfiguration.EmailMaxLength, email.GetMaxLength());
        Assert.Contains(entity.GetIndexes(), index =>
            index.IsUnique &&
            index.Properties.Count == 1 &&
            index.Properties[0].Name == nameof(Patient.Email));

        var constraints = entity.GetCheckConstraints().ToDictionary(
            constraint => constraint.Name!,
            constraint => constraint.Sql);

        Assert.Contains("CK_Patients_Phone_E164", constraints.Keys);
        Assert.Contains("\"Phone\" ~", constraints["CK_Patients_Phone_E164"]);
    }
}
