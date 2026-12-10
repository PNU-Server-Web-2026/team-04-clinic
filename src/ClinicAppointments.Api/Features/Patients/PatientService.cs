using System.Linq.Expressions;
using ClinicAppointments.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicAppointments.Api.Features.Patients;

/// <summary>
/// Сервіс пацієнтів на основі Entity Framework Core та PostgreSQL.
/// </summary>
public class PatientService(AppDbContext db) : IPatientService
{
    private static readonly Expression<Func<Patient, PatientResponse>> ResponseProjection = p => new()
    {
        Id = p.Id,
        FirstName = p.FirstName,
        LastName = p.LastName,
        BirthDate = p.BirthDate,
        Phone = p.Phone,
        Email = p.Email
    };

    private static readonly Func<Patient, PatientResponse> ToResponse = ResponseProjection.Compile();

    public async Task<IEnumerable<PatientResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await db.Patients
            .AsNoTracking()
            .Select(ResponseProjection)
            .ToListAsync(cancellationToken);
    }

    public async Task<PatientResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return await db.Patients
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(ResponseProjection)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<PatientResponse> CreateAsync(CreatePatientRequest request, CancellationToken cancellationToken)
    {
        var patient = new Patient
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            BirthDate = request.BirthDate,
            Phone = request.Phone,
            Email = request.Email
        };

        db.Patients.Add(patient);
        await db.SaveChangesAsync(cancellationToken);

        return ToResponse(patient);
    }

    public async Task<PatientResponse?> UpdateAsync(int id, UpdatePatientRequest request, CancellationToken cancellationToken)
    {
        var patient = await db.Patients
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (patient is null)
        {
            return null;
        }

        patient.FirstName = request.FirstName;
        patient.LastName = request.LastName;
        patient.BirthDate = request.BirthDate;
        patient.Phone = request.Phone;
        patient.Email = request.Email;

        await db.SaveChangesAsync(cancellationToken);

        return ToResponse(patient);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var patient = await db.Patients
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (patient is null)
        {
            return false;
        }

        db.Patients.Remove(patient);
        await db.SaveChangesAsync(cancellationToken);

        return true;
    }
}
