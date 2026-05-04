using System.Net;
using System.Net.Http.Json;
using AgregarContacto.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace AgregarContacto.Tests.Integration;

public class ContactosControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ContactosControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Create_ShouldReturnCreated_WhenDataIsUnique()
    {
        // Arrange
        var request = new CreateContactoRequest("John Doe", "987654321");

        // Act
        var response = await _client.PostAsJsonAsync("/api/contactos", request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var contacto = await response.Content.ReadFromJsonAsync<dynamic>();
        Assert.NotNull(contacto);
    }

    [Fact]
    public async Task Create_ShouldReturnConflict_WhenPhoneIsDuplicate()
    {
        // Arrange
        var request = new CreateContactoRequest("Duplicate User", "111222333");
        
        // First insertion
        await _client.PostAsJsonAsync("/api/contactos", request);

        // Act - Second insertion with same phone
        var response = await _client.PostAsJsonAsync("/api/contactos", request);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
