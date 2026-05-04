# Documentación de Arquitectura - API Contactos

## Visión General
Esta API REST ha sido diseñada y desarrollada aplicando principios de **Clean Architecture**, y **Alto Rendimiento**, explotando las capacidades modernas de **.NET 8/9** y **C# 12/13**.

Como Arquitecto de Soluciones, el objetivo no fue solo cumplir con un CRUD básico en memoria, sino sentar las bases de un sistema escalable, libre de bloqueos (*lock-free*) y optimizado en consumo de memoria.

## Decisiones Arquitectónicas y "El Porqué"

### 1. Inmutabilidad y Dominio (`Domain/Contacto.cs`)
- **Qué se hizo:** Se utilizó la sintaxis `record` de C# en lugar de clases tradicionales (`public record Contacto(...)`).
- **Por qué:** Los `records` proporcionan inmutabilidad por defecto y semántica de valor. Esto significa que una vez creado un contacto, su estado no puede ser mutado accidentalmente por otro hilo, lo cual es vital al usar persistencia en memoria (Singleton).

### 2. Result Pattern (`Common/Result.cs`)
- **Qué se hizo:** Implementación de un `readonly struct Result<T>` para manejar el éxito y error en las validaciones.
- **Por qué:** 
  1. El uso de un `struct` asegura **Zero-Allocations** en el *Heap* de memoria, reduciendo drásticamente el trabajo del *Garbage Collector* (GC).
  2. Evita el anti-patrón de lanzar Excepciones para control de flujo lógico. Las excepciones (ej. `throw new Exception("Teléfono duplicado")`) consumen muchos recursos de CPU. El patrón Result es mucho más veloz y predecible.

### 3. Persistencia Segura en Memoria (`Services/ContactService.cs`)
- **Qué se hizo:** Uso de `ConcurrentDictionary`, generación atómica de IDs con `Interlocked.Increment` y resolución de *Race Conditions* (TOCTOU) con la nueva primitiva `System.Threading.Lock` de C# 13 (.NET 9).
- **Por qué:** Un `List` o `Dictionary` estándar fallaría y lanzaría excepciones de colisión bajo concurrencia. `ConcurrentDictionary` maneja las lecturas sin bloqueos. Para la creación del ID, usar `.Count + 1` genera *Race Conditions* bajo estrés; por ello, `Interlocked.Increment(ref _currentId)` asegura que la asignación del ID sea una operación atómica a nivel de CPU. Adicionalmente, la validación de existencia telefónica (`.Any()`) junto a la inserción (`.TryAdd()`) no era atómica en sí misma; se encapsuló en un scope transaccional utilizando el nuevo `System.Threading.Lock`, eliminando el *overhead* de *allocations* del *Object Header* propio de los bloqueos antiguos `lock(object)`.

### 4. Manejo de Excepciones Moderno (`Infrastructure/GlobalExceptionHandler.cs`)
- **Qué se hizo:** Implementación de la interfaz `IExceptionHandler` de .NET 8.
- **Por qué:** Reemplaza a los viejos y obsoletos *Middlewares* personalizados (`try/catch` globales). `IExceptionHandler` se integra de forma más limpia al pipeline de ASP.NET Core, garantizando el cumplimiento del estándar de la industria **RFC 7807 (Problem Details for HTTP APIs)** sin overhead innecesario.

### 5. Controladores Delgados (`Controllers/ContactosController.cs`)
- **Qué se hizo:** Inyección de dependencias mediante constructores primarios (*Primary Constructors* de C# 12+) y mapeos HTTP estrictos.
- **Por qué:** Reduce el "ruido visual" (Boilerplate). El controlador delega toda la responsabilidad técnica al Servicio, analiza el `Result<T>` y traduce eso en respuestas HTTP puras (`200 OK`, `201 Created`, `409 Conflict`, `400 Bad Request`, `404 Not Found`).

## Conclusión Técnica
Esta implementación está preparada para evitar fugas de memoria al limitar las asignaciones, es completamente segura para hilos múltiples (Thread-Safe) y sigue de forma estricta los estándares de desarrollo Backend de grado Enterprise.
