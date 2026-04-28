using Microsoft.AspNetCore.Mvc;
using AgregarContacto.Services;

namespace AgregarContacto.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ContactosController(IContactService contactService) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() => Ok(contactService.GetAll());

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var result = contactService.GetById(id);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateContactoRequest request)
    {
        var result = contactService.Create(request.Nombre, request.Telefono);
        
        if (!result.IsSuccess)
        {
            if (result.Error!.StartsWith("CONFLICT"))
                return Conflict(new { error = result.Error });
                
            return BadRequest(new { error = result.Error });
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }
}

public record CreateContactoRequest(string Nombre, string Telefono);
