using System.Net;
using System.Net.Http.Json;
using ClinicAppointments.Api.Features.Doctors;
using Microsoft.AspNetCore.Mvc;

namespace ClinicAppointments.Api.Tests.Features.Doctors;

public class DoctorsApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public DoctorsApiTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAll_ReturnsDoctors()
    {
        var createRequest = new CreateDoctorRequest
        {
            FirstName = "Test",
            LastName = "Doctor",
            Email = "test@example.com",
            Phone = "+380501234567",
            LicenseNumber = "LIC12345",
            ExperienceYears = 5
        };

        var createResponse = await _client.PostAsJsonAsync("/api/doctors", createRequest);
        var createdDoctor = await createResponse.Content.ReadFromJsonAsync<DoctorResponse>();
        Assert.NotNull(createdDoctor);

        var response = await _client.GetAsync("/api/doctors");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var doctors = await response.Content.ReadFromJsonAsync<List<DoctorResponse>>();
        Assert.NotNull(doctors);
        Assert.Contains(doctors, d => d.Id == createdDoctor.Id);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenDoctorDoesNotExist()
    {
        var response = await _client.GetAsync("/api/doctors/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenIdIsNotInteger()
    {
        var response = await _client.GetAsync("/api/doctors/abc");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsCreatedWithLocationHeader()
    {
        var request = new CreateDoctorRequest
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john.doe@example.com",
            Phone = "+380501234567",
            LicenseNumber = "LIC12345",
            ExperienceYears = 5
        };

        var response = await _client.PostAsJsonAsync("/api/doctors", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var doctor = await response.Content.ReadFromJsonAsync<DoctorResponse>();
        Assert.NotNull(doctor);
        Assert.Equal("John", doctor.FirstName);
        Assert.Equal("Doe", doctor.LastName);
        Assert.Equal("john.doe@example.com", doctor.Email);
        Assert.Equal("+380501234567", doctor.Phone);
        Assert.Equal("LIC12345", doctor.LicenseNumber);
        Assert.Equal(5, doctor.ExperienceYears);
    }

    [Fact]
    public async Task GetById_ReturnsDoctor_WhenDoctorExists()
    {
        // Create a doctor first
        var createRequest = new CreateDoctorRequest
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane.smith@example.com",
            Phone = "+380507654321",
            LicenseNumber = "LIC67890",
            ExperienceYears = 10
        };

        var createResponse = await _client.PostAsJsonAsync("/api/doctors", createRequest);
        var createdDoctor = await createResponse.Content.ReadFromJsonAsync<DoctorResponse>();
        Assert.NotNull(createdDoctor);

        // Get the doctor by ID
        var response = await _client.GetAsync($"/api/doctors/{createdDoctor.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var doctor = await response.Content.ReadFromJsonAsync<DoctorResponse>();
        Assert.NotNull(doctor);
        Assert.Equal(createdDoctor.Id, doctor.Id);
        Assert.Equal("Jane", doctor.FirstName);
        Assert.Equal("Smith", doctor.LastName);
    }

    [Fact]
    public async Task Update_ReturnsNoContent_WhenDoctorExists()
    {
        var createRequest = new CreateDoctorRequest
        {
            FirstName = "Bob",
            LastName = "Johnson",
            Email = "bob@example.com",
            Phone = "+380501112223",
            LicenseNumber = "LIC11111",
            ExperienceYears = 3
        };

        var createResponse = await _client.PostAsJsonAsync("/api/doctors", createRequest);
        var createdDoctor = await createResponse.Content.ReadFromJsonAsync<DoctorResponse>();
        Assert.NotNull(createdDoctor);

        var updateRequest = new UpdateDoctorRequest
        {
            FirstName = "Robert",
            LastName = "Smith",
            Email = "robert@example.com",
            Phone = "+380501112224",
            LicenseNumber = "LIC22222",
            ExperienceYears = 8
        };

        var response = await _client.PutAsJsonAsync($"/api/doctors/{createdDoctor.Id}", updateRequest);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await _client.GetAsync($"/api/doctors/{createdDoctor.Id}");
        var updatedDoctor = await getResponse.Content.ReadFromJsonAsync<DoctorResponse>();
        Assert.NotNull(updatedDoctor);
        Assert.Equal("Robert", updatedDoctor.FirstName);
        Assert.Equal("Smith", updatedDoctor.LastName);
        Assert.Equal("robert@example.com", updatedDoctor.Email);
        Assert.Equal("+380501112224", updatedDoctor.Phone);
        Assert.Equal("LIC22222", updatedDoctor.LicenseNumber);
        Assert.Equal(8, updatedDoctor.ExperienceYears);
    }

    [Fact]
    public async Task Update_ReturnsNotFound_WhenDoctorDoesNotExist()
    {
        var updateRequest = new UpdateDoctorRequest
        {
            FirstName = "Robert",
            LastName = "Smith",
            Email = "robert@example.com",
            Phone = "+380501112224",
            LicenseNumber = "LIC22222",
            ExperienceYears = 8
        };

        var response = await _client.PutAsJsonAsync("/api/doctors/999", updateRequest);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenDoctorExists()
    {
        // Create a doctor first
        var createRequest = new CreateDoctorRequest
        {
            FirstName = "Alice",
            LastName = "Williams",
            Email = "alice@example.com",
            Phone = "+380503334445",
            LicenseNumber = "LIC22222",
            ExperienceYears = 7
        };

        var createResponse = await _client.PostAsJsonAsync("/api/doctors", createRequest);
        var createdDoctor = await createResponse.Content.ReadFromJsonAsync<DoctorResponse>();
        Assert.NotNull(createdDoctor);

        // Delete the doctor
        var response = await _client.DeleteAsync($"/api/doctors/{createdDoctor.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify deletion
        var getResponse = await _client.GetAsync($"/api/doctors/{createdDoctor.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenDoctorDoesNotExist()
    {
        var response = await _client.DeleteAsync("/api/doctors/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ConcurrentUpdates_ReturnsNoContent()
    {
        var createRequest = new CreateDoctorRequest
        {
            FirstName = "Concurrent",
            LastName = "Test",
            Email = "concurrent@example.com",
            Phone = "+380501234567",
            LicenseNumber = "CONCURRENT001",
            ExperienceYears = 5
        };

        var createResponse = await _client.PostAsJsonAsync("/api/doctors", createRequest);
        var createdDoctor = await createResponse.Content.ReadFromJsonAsync<DoctorResponse>();
        Assert.NotNull(createdDoctor);

        var tasks = Enumerable.Range(0, 10).Select(async i =>
        {
            var updateRequest = new UpdateDoctorRequest
            {
                FirstName = $"Updated First {i}",
                LastName = "Test",
                Email = "concurrent@example.com",
                Phone = "+380501234567",
                LicenseNumber = "CONCURRENT001",
                ExperienceYears = 5 + i
            };
            return await _client.PutAsJsonAsync($"/api/doctors/{createdDoctor.Id}", updateRequest);
        }).ToArray();

        var responses = await Task.WhenAll(tasks);

        Assert.All(responses, response => Assert.Equal(HttpStatusCode.NoContent, response.StatusCode));
    }

        public static TheoryData<string, string?> InvalidDoctorFields => new()
    {
        { "FirstName", null },
        { "FirstName", "" },
        { "FirstName", "   " },
        { "FirstName", new string('A', 101) },

        { "LastName", null },
        { "LastName", "" },
        { "LastName", "   " },
        { "LastName", new string('A', 101) },

        { "Email", "invalid-email" },
        { "Email", "" },
        { "Email", "doctor@" },
        { "Email", "@example.com" },
        { "Email", "doctor..name@example.com" },

        { "LicenseNumber", null },
        { "LicenseNumber", "" },
        { "LicenseNumber", "   " },
        { "LicenseNumber", new string('A', 21) },

        { "ExperienceYears", "-1" },
        { "ExperienceYears", "61" }
    };

    private static CreateDoctorRequest CreateValidRequest()
    {
        return new CreateDoctorRequest
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Phone = "+380501234567",
            LicenseNumber = "LIC12345",
            ExperienceYears = 10
        };
    }

    private static CreateDoctorRequest CreateInvalidRequest(
        string field,
        string? value)
    {
        var request = CreateValidRequest();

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

            "Email" => request with
            {
                Email = value
            },

            "LicenseNumber" => request with
            {
                LicenseNumber = value!
            },

            "ExperienceYears" => request with
            {
                ExperienceYears = int.Parse(value!)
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
    [MemberData(nameof(InvalidDoctorFields))]
    public async Task Create_ReturnsBadRequest_WhenRequestIsInvalid(
        string field,
        string? value)
    {
        var request = CreateInvalidRequest(field, value);

        var response = await _client.PostAsJsonAsync(
            "/api/doctors", request);

        await AssertValidationError(response, field);
    }

    [Theory]
    [MemberData(nameof(InvalidDoctorFields))]
    public async Task Update_ReturnsBadRequest_WhenRequestIsInvalid(
        string field,
        string? value)
    {
        var originalRequest = CreateValidRequest();

        var createResponse = await _client.PostAsJsonAsync(
            "/api/doctors", originalRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdDoctor = await createResponse.Content
            .ReadFromJsonAsync<DoctorResponse>();

        Assert.NotNull(createdDoctor);

        var invalidRequest = CreateInvalidRequest(field, value);

        var updateRequest = new UpdateDoctorRequest
        {
            FirstName = invalidRequest.FirstName,
            LastName = invalidRequest.LastName,
            Email = invalidRequest.Email,
            Phone = invalidRequest.Phone,
            LicenseNumber = invalidRequest.LicenseNumber,
            ExperienceYears = invalidRequest.ExperienceYears
        };

        var response = await _client.PutAsJsonAsync(
            $"/api/doctors/{createdDoctor.Id}", updateRequest);

        await AssertValidationError(response, field);

        var getResponse = await _client.GetAsync(
            $"/api/doctors/{createdDoctor.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var unchangedDoctor = await getResponse.Content
            .ReadFromJsonAsync<DoctorResponse>();

        Assert.NotNull(unchangedDoctor);
        Assert.Equal(originalRequest.FirstName, unchangedDoctor.FirstName);
        Assert.Equal(originalRequest.LastName, unchangedDoctor.LastName);
        Assert.Equal(originalRequest.Email, unchangedDoctor.Email);
        Assert.Equal(originalRequest.Phone, unchangedDoctor.Phone);
        Assert.Equal(originalRequest.LicenseNumber, unchangedDoctor.LicenseNumber);
        Assert.Equal(originalRequest.ExperienceYears, unchangedDoctor.ExperienceYears);
    }

    [Theory]
    [InlineData(0, 60)]
    [InlineData(60, 0)]
    public async Task CreateAndUpdate_AcceptValidBoundaryExperienceYears(
        int createExperience,
        int updateExperience)
    {
        var createRequest = CreateValidRequest() with
        {
            ExperienceYears = createExperience
        };

        var createResponse = await _client.PostAsJsonAsync(
            "/api/doctors", createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdDoctor = await createResponse.Content
            .ReadFromJsonAsync<DoctorResponse>();

        Assert.NotNull(createdDoctor);
        Assert.Equal(createExperience, createdDoctor.ExperienceYears);

        var updateRequest = new UpdateDoctorRequest
        {
            FirstName = createRequest.FirstName,
            LastName = createRequest.LastName,
            Email = createRequest.Email,
            Phone = createRequest.Phone,
            LicenseNumber = createRequest.LicenseNumber,
            ExperienceYears = updateExperience
        };

        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/doctors/{createdDoctor.Id}", updateRequest);

        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var getResponse = await _client.GetAsync(
            $"/api/doctors/{createdDoctor.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var updatedDoctor = await getResponse.Content
            .ReadFromJsonAsync<DoctorResponse>();

        Assert.NotNull(updatedDoctor);
        Assert.Equal(updateExperience, updatedDoctor.ExperienceYears);
    }

    [Fact]
    public async Task CreateAndUpdate_AcceptNullOptionalEmail()
    {
        var createRequest = CreateValidRequest() with
        {
            Email = null
        };

        var createResponse = await _client.PostAsJsonAsync(
            "/api/doctors", createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdDoctor = await createResponse.Content
            .ReadFromJsonAsync<DoctorResponse>();

        Assert.NotNull(createdDoctor);
        Assert.Null(createdDoctor.Email);

        var updateRequest = new UpdateDoctorRequest
        {
            FirstName = "Updated",
            LastName = "Doctor",
            Email = null,
            Phone = createRequest.Phone,
            LicenseNumber = createRequest.LicenseNumber,
            ExperienceYears = createRequest.ExperienceYears
        };

        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/doctors/{createdDoctor.Id}", updateRequest);

        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);

        var getResponse = await _client.GetAsync(
            $"/api/doctors/{createdDoctor.Id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var updatedDoctor = await getResponse.Content
            .ReadFromJsonAsync<DoctorResponse>();

        Assert.NotNull(updatedDoctor);
        Assert.Null(updatedDoctor.Email);
        Assert.Equal("Updated", updatedDoctor.FirstName);
    }
}
