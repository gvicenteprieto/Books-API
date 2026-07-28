# Books API

API REST para la gestión de un catálogo de libros, desarrollada en **C#** con **.NET 8**.  
Incluye operaciones CRUD, búsqueda por título, borrado lógico, consumo de API externa, documentación Swagger, pruebas unitarias y soporte para Docker.

---

## Tecnologías

- **C# / .NET 8**
- **ASP.NET Core**
- **Entity Framework Core** (con MySQL)
- **Swagger / OpenAPI**
- **xUnit** + **Moq** (pruebas unitarias)
- **Docker** (contenedorización)

---

## Estructura del proyecto

El proyecto sigue una arquitectura limpia en capas:

- **AppExamen.Abstractions.Models** → Modelos DTO.
- **AppExamen.Abstractions.Interfaces** → Definición de repositorios y servicios.
- **AppExamen.Data** → Contexto de EF Core, entidades y repositorios.
- **AppExamen.Infrastructure** → Servicios (consumo de API externa).
- **AppExamen.Backend** → Controladores, configuración de Swagger y punto de entrada.
- **AppExamen.Tests** → Pruebas unitarias.

---

## Endpoints principales

| Método | Endpoint | Descripción |
| :--- | :--- | :--- |
| `GET` | `/Books/GetAllBooks` | Obtiene todos los libros no eliminados. |
| `GET` | `/Books/SearchBookByTitle?criteria=...` | Busca libros por título. |
| `GET` | `/Books/NonDeletedBooks` | Obtiene libros con `IsDeleted = false`. |
| `POST` | `/Books/Consume` | Consume una API externa y guarda los libros en la base de datos. |

---

## Ejecución con Docker (recomendado)

1. **Clonar el repositorio**:

   ```bash
   git clone https://github.com/gvicenteprieto/Books-API.git
   cd Books-API
      ```

2. **Construir la imagen**:

   ```bash
   docker build -t books-api -f AppExamen.Backend/Dockerfile .
      ```

3. **Ejecutar el contenedor** (ajusta la cadena de conexión según tu entorno):

   ```bash
   docker run -p 8080:8080 -e CONNECTIONSTRING="Server=host.docker.internal;Port=3307;Database=AppExamen;User=root;Password=Dev!123;TreatTinyAsBoolean=True" books-api
      ```

4. Abrir http://localhost:8080/swagger para ver la documentación interactiva.

---

## Ejecución sin Docker

1. **Restaurar los paquetes**:

  ```bash
  dotnet restore
      ```

2. **Configurar la cadena de conexión** en AppExamen.Backend/appsettings.json (o usa variables de entorno).

3. **Ejecutar el proyecto**:

  ```bash
  cd AppExamen.Backend
  dotnet run
      ```

4. **Abrir** https://localhost:7054/swagger.

---

## Pruebas unitarias

Ejecutar las pruebas con:

  ```bash
  dotnet test
      ```

---

## Capturas de pantalla

![Swagger UI](./docs/swagger-ui.png)

---

## Licencia

MIT
