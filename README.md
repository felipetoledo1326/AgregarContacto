# API de Gestión de Contactos - .NET 8/9 High Performance

## Descripción
Esta es una solución backend de alto rendimiento diseñada bajo principios de **Clean Architecture** y **Domain-Driven Design (DDD)**. El sistema permite la gestión de contactos garantizando la integridad de los datos en entornos concurrentes mediante el uso de las últimas capacidades del runtime de .NET.

## 🚀 Prerrequisitos
*   **.NET 8.0 SDK** o superior (Recomendado .NET 9 para soporte total de C# 13).
*   Visual Studio 2022 (v17.12+) o VS Code con el C# Dev Kit.

## 🛠️ Ejecución Local
1.  Clonar el repositorio.
2.  Navegar a la carpeta del proyecto:
    ```bash
    cd AgregarContacto/AgregarContacto
    ```
3.  Restaurar dependencias y ejecutar:
    ```bash
    dotnet run
    ```
4.  La API estará disponible en: `https://localhost:7123` (verificar `launchSettings.json`).

## 📖 Documentación de la API (Swagger)
El proyecto incluye soporte nativo para OpenAPI. Una vez en ejecución, puede acceder a la interfaz interactiva en:
👉 [https://localhost:7123/swagger](https://localhost:7123/swagger)

## 🏛️ Arquitectura y Decisiones de Diseño

### 1. Inmutabilidad y Records
Se han utilizado **C# Records** para definir las entidades de dominio y peticiones. Esto asegura que una vez creado un contacto, su estado no pueda ser alterado accidentalmente, facilitando el debugging y la seguridad de hilos.

### 2. Sincronización de Concurrencia Avanzada
Para garantizar la **unicidad atómica del número de teléfono** en un almacenamiento en memoria:
*   Se utiliza el nuevo objeto **`System.Threading.Lock` (C# 13)** para proteger la sección crítica de validación.
*   Se emplea **`Interlocked.Increment`** para la generación segura de identificadores únicos sin bloqueos pesados.
*   El almacenamiento principal reside en un **`ConcurrentDictionary`**, optimizado para lecturas masivas desde múltiples hilos.

### 3. Inyección de Dependencias (DI)
Se sigue el principio de inversión de dependencias, registrando el `ContactService` como un **Singleton** para mantener el estado consistente a través de todas las peticiones HTTP.

### 4. Manejo Global de Excepciones
Implementa un `IExceptionHandler` personalizado que intercepta errores no controlados y los transforma en respuestas RFC 7807 (Problem Details), ocultando detalles internos y exponiendo solo información segura.
