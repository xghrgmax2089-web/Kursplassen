using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Kursplassen.Api.DTOs.Auth;
using Kursplassen.Api.DTOs.Courses;
using Kursplassen.Api.DTOs.Registrations;

namespace Kursplassen.Tests.Integration;

public class ApiTests : IClassFixture<KursplassenApiFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly KursplassenApiFactory _factory;

    public ApiTests(KursplassenApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Participant_CanRegisterLoginAndSeeOwnRegistration()
    {
        var client = _factory.CreateClient();

        var registerResponse = await client.PostAsJsonAsync("/api/auth/register", new
        {
            email = "integration@example.com",
            password = "Passord123!",
            displayName = "Integration Test"
        });
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);

        var auth = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>(JsonOptions);
        Assert.NotNull(auth);
        Assert.Equal("Participant", auth.Role);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);

        var courses = await client.GetFromJsonAsync<List<CourseResponse>>("/api/courses", JsonOptions);
        var python = Assert.Single(courses!, c => c.Title == "Grunnleggende Python");

        var registrationResponse = await client.PostAsync($"/api/courses/{python.Id}/registrations", null);
        Assert.Equal(HttpStatusCode.Created, registrationResponse.StatusCode);

        var mine = await client.GetFromJsonAsync<List<RegistrationResponse>>("/api/registrations/mine", JsonOptions);
        var registration = Assert.Single(mine!);
        Assert.Equal(python.Id, registration.CourseId);
        Assert.True(registration.IsActive);
    }

    [Fact]
    public async Task CreateCourse_WithoutToken_Returns401()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/courses", new
        {
            title = "Test course",
            description = "A course for testing.",
            startsAtUtc = "2027-01-15T09:00:00Z",
            endsAtUtc = "2027-01-15T12:00:00Z",
            location = "Online",
            capacity = 5
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}