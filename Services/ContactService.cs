using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using AgregarContacto.Common;
using AgregarContacto.Domain;

namespace AgregarContacto.Services;

public sealed class ContactService : IContactService
{
    private readonly ConcurrentDictionary<int, Contacto> _contactos = new();
    private readonly Lock _syncLock = new();
    private int _currentId;

    public IEnumerable<Contacto> GetAll() => _contactos.Values;

    public Result<Contacto> GetById(int id)
    {
        return _contactos.TryGetValue(id, out var contacto) 
            ? Result<Contacto>.Success(contacto) 
            : Result<Contacto>.Failure("Contacto no encontrado.");
    }

    public Result<Contacto> Create(string nombre, string telefono)
    {
        if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(telefono))
            return Result<Contacto>.Failure("Nombre y Teléfono son obligatorios.");

        lock (_syncLock)
        {
            if (_contactos.Values.Any(c => c.Telefono == telefono))
                return Result<Contacto>.Failure("CONFLICT: El teléfono ya existe.");

            int newId = Interlocked.Increment(ref _currentId);
            var nuevoContacto = new Contacto(newId, nombre, telefono);
            
            _contactos.TryAdd(newId, nuevoContacto);
            return Result<Contacto>.Success(nuevoContacto);
        }
    }
}
