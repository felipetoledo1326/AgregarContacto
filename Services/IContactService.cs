using System.Collections.Generic;
using AgregarContacto.Common;
using AgregarContacto.Domain;

namespace AgregarContacto.Services;

public interface IContactService
{
    IEnumerable<Contacto> GetAll();
    Result<Contacto> GetById(int id);
    Result<Contacto> Create(string nombre, string telefono);
}
