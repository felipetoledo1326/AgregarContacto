using AgregarContacto.Services;
using AgregarContacto.Domain;
using Xunit;

namespace AgregarContacto.Tests.Unit;

public class ContactServiceTests
{
    [Fact]
    public void Create_ShouldReturnFailure_WhenPhoneAlreadyExists()
    {
        // Arrange
        var service = new ContactService();
        var nombre = "Test User";
        var telefono = "123456789";
        service.Create(nombre, telefono);

        // Act
        var result = service.Create("Another User", telefono);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("CONFLICT: El teléfono ya existe.", result.Error);
    }

    [Fact]
    public void Create_ShouldReturnSuccess_WhenPhoneIsUnique()
    {
        // Arrange
        var service = new ContactService();
        var nombre = "Test User";
        var telefono = "123456789";

        // Act
        var result = service.Create(nombre, telefono);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(telefono, result.Value.Telefono);
    }
}
