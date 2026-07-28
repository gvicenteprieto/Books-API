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

## Requisitos previos

- **.NET 8 SDK** ([descargar](https://dotnet.microsoft.com/download))
- **Docker** (opcional, pero recomendado) o **MySQL** instalado localmente.

---

## Configuración de la base de datos

1. **Crear la base de datos** (ejemplo con MySQL):

```sql
CREATE DATABASE AppExamen;
```

2. **Crear la tabla Books**:

```sql
CREATE TABLE IF NOT EXISTS `Books` (
    `Id` VARCHAR(50) NOT NULL,
    `Title` VARCHAR(255) NOT NULL,
    `Author` VARCHAR(255) NULL,
    `Catalog` VARCHAR(50) NULL,
    `Editorial` VARCHAR(255) NULL,
    `CreatedBy` VARCHAR(255) NULL,
    `CreatedOn` DATETIME NOT NULL,
    `IsDeleted` BOOLEAN NOT NULL DEFAULT FALSE,
    `LoadDate` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `UpdatedOn` DATETIME NULL,
    `UpdatedBy` VARCHAR(255) NULL,
    PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
```

3. **Ajustar la cadena de conexión** en AppExamen.Backend/appsettings.json:

```json
"ConnectionStrings": {
    "CONNECTIONSTRING": "Server=host.docker.internal;Port=3306;Database=AppExamen;User=root;Password=tu_contraseña;TreatTinyAsBoolean=True"
}
```


## Ejecución con Docker (recomendado)

1. **Clonar el repositorio**:

```bash
git clone https://github.com/gvicenteprieto/Books-API.git
cd Books-API
```

2. **Levantar el contenedor de MySQL** (si se usa docker-compose, ajustar según configuración):

```bash
docker run --name mysql-books -e MYSQL_ROOT_PASSWORD=Dev!123 -p 3307:3306 -d mysql:latest
```

3. **Construir la imagen de la API**:

```bash
docker build -t books-api -f AppExamen.Backend/Dockerfile .
```

3. **Ejecutar el contenedor** (ajustaR la cadena de conexión según entorno):

```bash
docker run -p 8080:8080 -e CONNECTIONSTRING="Server=host.docker.internal;Port=3307;Database=AppExamen;User=root;Password=Dev!123;TreatTinyAsBoolean=True" books-api
```

4. Abrir https://localhost:55647/swagger/ (o el puerto que haya mapeado) para ver la documentación interactiva.

---

## Ejecución sin Docker

1. **Restaurar los paquetes**:

```bash
dotnet restore
```

2. **Configurar la cadena de conexión** en AppExamen.Backend/appsettings.json (o mediante variables de entorno).

3. **Ejecutar el proyecto**:

```bash
cd AppExamen.Backend
dotnet run
```

4. **Abrir** https://localhost:7054/swagger (el puerto puede variar; mirar la salida de la consola).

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
