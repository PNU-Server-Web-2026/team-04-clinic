using System.Net;
using System.Net.Http.Json;
using ClinicAppointments.Api.Features.Patients;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Api.Tests.Features.Patients;

public class PatientsApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public PatientsApiTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsPatients()
    {
        var createRequest = new CreatePatientRequest
        {
            FirstName = "Test",
            LastName = "Patient",
            BirthDate = new DateOnly(1990, 1, 1),
            Phone = "+380501234567",
            Email = "test@example.com"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/patients", createRequest);
        var createdPatient = await createResponse.Content.ReadFromJsonAsync<PatientResponse>();
        Assert.NotNull(createdPatient);

        var response = await _client.GetAsync("/api/patients");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var patients = await response.Content.ReadFromJsonAsync<List<PatientResponse>>();
        Assert.NotNull(patients);
        Assert.Contains(patients, p => p.Id == createdPatient.Id);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenPatientDoesNotExist()
    {
        var response = await _client.GetAsync("/api/patients/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenIdIsNotInteger()
    {
        var response = await _client.GetAsync("/api/patients/abc");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsCreatedWithLocationHeader()
    {
        var request = new CreatePatientRequest
        {
            FirstName = "John",
            LastName = "Doe",
            BirthDate = new DateOnly(1985, 5, 15),
            Phone = "+380509876543",
            Email = "john.doe@example.com"
        };

        var response = await _client.PostAsJsonAsync("/api/patients", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var patient = await response.Content.ReadFromJsonAsync<PatientResponse>();
        Assert.NotNull(patient);
        Assert.Equal("John", patient.FirstName);
        Assert.Equal("Doe", patient.LastName);
        Assert.Equal(new DateOnly(1985, 5, 15), patient.BirthDate);
        Assert.Equal("+380509876543", patient.Phone);
        Assert.Equal("john.doe@example.com", patient.Email);
    }

    [Fact]
    public async Task GetById_ReturnsPatient_WhenPatientExists()
    {
        var createRequest = new CreatePatientRequest
        {
            FirstName = "Jane",
            LastName = "Smith",
            BirthDate = new DateOnly(1992, 8, 20),
            Phone = "+380501112223",
            Email = "jane.smith@example.com"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/patients", createRequest);
        var createdPatient = await createResponse.Content.ReadFromJsonAsync<PatientResponse>();
        Assert.NotNull(createdPatient);

        var response = await _client.GetAsync($"/api/patients/{createdPatient.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var patient = await response.Content.ReadFromJsonAsync<PatientResponse>();
        Assert.NotNull(patient);
        Assert.Equal(createdPatient.Id, patient.Id);
        Assert.Equal("Jane", patient.FirstName);
        Assert.Equal("Smith", patient.LastName);
    }

    [Fact]
    public async Task Update_ReturnsNoContent_WhenPatientExists()
    {
        var createRequest = new CreatePatientRequest
        {
            FirstName = "Bob",
            LastName = "Johnson",
            BirthDate = new DateOnly(1988, 3, 10),
            Phone = "+380503334445",
            Email = "bob@example.com"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/patients", createRequest);
        var createdPatient = await createResponse.Content.ReadFromJsonAsync<PatientResponse>();
        Assert.NotNull(createdPatient);

        var updateRequest = new UpdatePatientRequest
        {
            FirstName = "Robert",
            LastName = "Williams",
            BirthDate = new DateOnly(1988, 3, 10),
            Phone = "+380503334446",
            Email = "robert@example.com"
        };

        var response = await _client.PutAsJsonAsync($"/api/patients/{createdPatient.Id}", updateRequest);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await _client.GetAsync($"/api/patients/{createdPatient.Id}");
        var updatedPatient = await getResponse.Content.ReadFromJsonAsync<PatientResponse>();
        Assert.NotNull(updatedPatient);
        Assert.Equal("Robert", updatedPatient.FirstName);
        Assert.Equal("Williams", updatedPatient.LastName);
        Assert.Equal("+380503334446", updatedPatient.Phone);
        Assert.Equal("robert@example.com", updatedPatient.Email);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenPatientDoesNotExist()
    {
        var updateRequest = new UpdatePatientRequest
        {
            FirstName = "Robert",
            LastName = "Williams",
            BirthDate = new DateOnly(1988, 3, 10),
            Phone = "+380503334446",
            Email = "robert@example.com"
        };

        var response = await _client.PutAsJsonAsync("/api/patients/999", updateRequest);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenPatientExists()
    {
        var createRequest = new CreatePatientRequest
        {
            FirstName = "Alice",
            LastName = "Brown",
            BirthDate = new DateOnly(1995, 12, 5),
            Phone = "+380505556667",
            Email = "alice@example.com"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/patients", createRequest);
        var createdPatient = await createResponse.Content.ReadFromJsonAsync<PatientResponse>();
        Assert.NotNull(createdPatient);

        var response = await _client.DeleteAsync($"/api/patients/{createdPatient.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await _client.GetAsync($"/api/patients/{createdPatient.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenPatientDoesNotExist()
    {
        var response = await _client.DeleteAsync("/api/patients/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ConcurrentUpdates_ReturnsNoContent()
    {
        var createRequest = new CreatePatientRequest
        {
            FirstName = "Concurrent",
            LastName = "Test",
            BirthDate = new DateOnly(1990, 1, 1),
            Phone = "+380501234567",
            Email = "concurrent@example.com"
        };

        var createResponse = await _client.PostAsJsonAsync("/api/patients", createRequest);
        var createdPatient = await createResponse.Content.ReadFromJsonAsync<PatientResponse>();
        Assert.NotNull(createdPatient);

        var tasks = Enumerable.Range(0, 10).Select(async i =>
        {
            var updateRequest = new UpdatePatientRequest
            {
                FirstName = $"Updated First {i}",
                LastName = "Test",
                BirthDate = new DateOnly(1990, 1, 1),
                Phone = "+380501234567",
                Email = "concurrent@example.com"
            };

            return await _client.PutAsJsonAsync($"/api/patients/{createdPatient.Id}", updateRequest);
        }).ToArray();

        var responses = await Task.WhenAll(tasks);

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NoContent, response.StatusCode));
    }

    public static TheoryData<string, string?> InvalidPatientFields => new()
    {
        { "FirstName", null },
        { "FirstName", "" },
        { "FirstName", "   " },
        { "LastName", null },
        { "LastName", "" },
        { "LastName", "   " },
        { "BirthDate", "future" },
        { "BirthDate", "too-old" },
        { "Phone", "0501234567" },
        { "Phone", "+380ABC123456" },
        { "Phone", "+1234567890123456" },
        { "Phone", "+0123456789" },
        { "Phone", "" },
        { "Phone", "+380 50 1234567" },
        { "Email", "invalid-email" },
        { "Email", "" },
        { "Email", "patient..name@example.com" }
    };

    private static CreatePatientRequest CreateValidRequest()
    {
        return new CreatePatientRequest
        {
            FirstName = "John",
            LastName = "Doe",
            BirthDate = new DateOnly(1990, 1, 1),
            Phone = "+380501234567",
            Email = "john@example.com"
        };
    }

    private static CreatePatientRequest CreateInvalidRequest(
        string field,
        string? value)
    {
        var request = CreateValidRequest();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        return field switch
        {
            "FirstName" => request with
            {
                FirstName = value!
            },

            "LastName" => request with
            {
                LastName = value!
            },

            "BirthDate" => request with
            {
                BirthDate = value == "future"
                    ? today.AddDays(1)
                    : today.AddYears(-121)
            },

            "Phone" => request with
            {
                Phone = value
            },

            "Email" => request with
            {
                Email = value
            },

            _ => throw new ArgumentException(
                "Unknown validation field.", nameof(field))
        };
    }

    private static async Task AssertValidationError(
        HttpResponseMessage response,
        string expectedField)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content
            .ReadFromJsonAsync<ValidationProblemDetails>();

        Assert.NotNull(problem);
        Assert.Equal(400, problem.Status);
        Assert.True(problem.Errors.ContainsKey(expectedField));
        Assert.NotEmpty(problem.Errors[expectedField]);
    }

    [Theory]
    [MemberData(nameof(InvalidPatientFields))]
    public async Task Create_ReturnsBadRequest_WhenRequestIsInvalid(
        string field,
        string? value)
    {
        var request = CreateInvalidRequest(field, value);

        var response = await _client.PostAsJsonAsync(
            "/api/patients", request);

        await AssertValidationError(response, field);
    }

    [Theory]
    [MemberData(nameof(InvalidPatientFields))]
    public async Task Update_ReturnsBadRequest_WhenRequestIsInvalid(
        string field,
        string? value)
    {
        var originalRequest = CreateValidRequest();

        var createResponse = await _client.PostAsJsonAsync(
            "/api/patients", originalRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdPatient = await createResponse.Content
            .ReadFromJsonAsync<PatientResponse>();

        Assert.NotNull(createdPatient);

        var invalidRequest = CreateInvalidRequest(field, value);

        var updateRequest = new UpdatePatientRequest
        {
            FirstName = invalidRequest.FirstName,
            LastName = invalidRequest.LastName,
            BirthDate = invalidRequest.BirthDate,
            Phone = invalidRequest.Phone,
            Email = invalidRequest.Email
        };

        var response = await _client.PutAsJsonAsync(
            $"/api/patients/{createdPatient.Id}", updateRequest);

        await AssertValidationError(response, field);

        var getResponse = await _client.GetAsync(
            $"/api/patients/{createdPatient.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var unchangedPatient = await getResponse.Content
            .ReadFromJsonAsync<PatientResponse>();

        Assert.NotNull(unchangedPatient);
        Assert.Equal(originalRequest.FirstName, unchangedPatient.FirstName);
        Assert.Equal(originalRequest.LastName, unchangedPatient.LastName);
        Assert.Equal(originalRequest.BirthDate, unchangedPatient.BirthDate);
        Assert.Equal(originalRequest.Phone, unchangedPatient.Phone);
        Assert.Equal(originalRequest.Email, unchangedPatient.Email);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(120)]
    public async Task CreateAndUpdate_AcceptValidBoundaryAges(int age)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var birthDate = today.AddYears(-age);

        var createRequest = CreateValidRequest() with
        {
            BirthDate = birthDate
        };

        var createResponse = await _client.PostAsJsonAsync(
            "/api/patients", createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdPatient = await createResponse.Content
            .ReadFromJsonAsync<PatientResponse>();

        Assert.NotNull(createdPatient);
        Assert.Equal(birthDate, createdPatient.BirthDate);

        var updateRequest = new UpdatePatientRequest
        {
            FirstName = "Updated",
            LastName = "Patient",
            BirthDate = birthDate,
            Phone = "+380501234567",
            Email = "updated@example.com"
        };

        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/patients/{createdPatient.Id}", updateRequest);

        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var getResponse = await _client.GetAsync(
            $"/api/patients/{createdPatient.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var updatedPatient = await getResponse.Content
            .ReadFromJsonAsync<PatientResponse>();

        Assert.NotNull(updatedPatient);
        Assert.Equal(birthDate, updatedPatient.BirthDate);
        Assert.Equal("Updated", updatedPatient.FirstName);
    }

    [Fact]
    public async Task CreateAndUpdate_AcceptNullOptionalContacts()
    {
        var createRequest = CreateValidRequest() with
        {
            Phone = null,
            Email = null
        };

        var createResponse = await _client.PostAsJsonAsync(
            "/api/patients", createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdPatient = await createResponse.Content
            .ReadFromJsonAsync<PatientResponse>();

        Assert.NotNull(createdPatient);
        Assert.Null(createdPatient.Phone);
        Assert.Null(createdPatient.Email);

        var updateRequest = new UpdatePatientRequest
        {
            FirstName = "Updated",
            LastName = "Patient",
            BirthDate = createRequest.BirthDate,
            Phone = null,
            Email = null
        };

        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/patients/{createdPatient.Id}", updateRequest);

        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);
    }
}
