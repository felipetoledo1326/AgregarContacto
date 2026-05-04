using AgregarContacto.Controllers;
using AgregarContacto.Services;
using AgregarContacto.Common;
using AgregarContacto.Domain;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace AgregarContacto.Tests.Unit;

public class ContactosControllerTests
{
    private readonly Mock<IContactService> _serviceMock;
    private readonly ContactosController _controller;

    public ContactosControllerTests()
    {
        _serviceMock = new Mock<IContactService>();
        _controller = new ContactosController(_serviceMock.Object);
    }

    [Fact]
    public void Create_ShouldReturnConflict_WhenServiceReturnsConflict()
    {
        // Arrange
        var request = new CreateContactoRequest("User", "123");
        _serviceMock.Setup(s => s.Create(request.Nombre, request.Telefono))
            .Returns(Result<Contacto>.Failure("CONFLICT: El teléfono ya existe."));

        // Act
        var result = _controller.Create(request);

        // Assert
        var conflictResult = Assert.IsType<ConflictObjectResult>(result);
        Assert.Equal(409, conflictResult.StatusCode);
    }

    [Fact]
    public void Create_ShouldReturnCreated_WhenServiceReturnsSuccess()
    {
        // Arrange
        var request = new CreateContactoRequest("User", "123");
        var contacto = new Contacto(1, "User", "123");
        _serviceMock.Setup(s => s.Create(request.Nombre, request.Telefono))
            .Returns(Result<Contacto>.Success(contacto));

        // Act
        var result = _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(201, createdResult.StatusCode);
    }
}
