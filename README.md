# 📚 SGIbiblioteca — Proyecto Final (Programación III / ITLA)

Repositorio del **Proyecto Final de Programación III (ITLA)** sobre el **Sistema de Gestión Integral de Biblioteca (`SGIbiblioteca`)**, gestionado bajo metodología **Agile-Scrum** (Proyecto Jira: `SGIPF`) con suite de pruebas automatizadas E2E en **Selenium WebDriver** (`SGI.SeleniumTests`).

---

## 🛠️ Tecnologías del Proyecto

- **Backend / Web:** ASP.NET Core 8 MVC (`SGI.WEB`) + Web API REST (`SGI.APII`)
- **ORM y Base de Datos:** Entity Framework Core 8 + SQL Server (`SigebiDB`)
- **Frontend:** Razor Views + Bootstrap + jQuery
- **Autenticación:** Cookie Authentication con roles (`Bibliotecario`, `Estudiante`, `Docente`)
- **Pruebas Automatizadas E2E:** NUnit + Selenium WebDriver 4 + Page Object Model (`SGI.SeleniumTests`)

---

## 🧪 Cobertura de Pruebas Automatizadas (`US-01` a `US-10`)

- **Herramienta:** Selenium WebDriver *(sin uso de Selenium IDE)*
- **Historias de usuario cubiertas (`SGIPF`):**
  - `US-01` (`US01_LoginTests.cs`): Inicio y cierre de sesión como Bibliotecario.
  - `US-02` (`US02_CreateLibroTests.cs`): Registro de nuevo libro en el catálogo.
  - `US-03` (`US03_ReadLibroTests.cs`): Consulta de listado, buscador y detalle de libros.
  - `US-04` (`US04_UpdateLibroTests.cs`): Modificación de libros existentes.
  - `US-05` (`US05_DeleteLibroTests.cs`): Eliminación lógica de libros.
  - `US-06` (`US06_PrestamoSolicitarTests.cs`): Solicitud y consulta de préstamos por rol y notificación al bibliotecario.
  - `US-07` (`US07_AprobarRechazarPrestamoTests.cs`): Aprobación/rechazo de préstamos, validación de fecha límite y notificaciones.
  - `US-08` (`US08_DevolucionTests.cs`): Registro de devoluciones, cierre de préstamo y bloqueo contra duplicados.
  - `US-09` (`US09_UsuarioCrudTests.cs`): Gestión CRUD de usuarios y control de acceso por rol.
  - `US-10` (`US10_PenalizacionYReportesTests.cs`): Penalizaciones con cierre automático de préstamo y reportes bibliotecarios.

- **Evidencias generadas automáticamente al ejecutar la suite:**
  - Reporte HTML con resultados de ejecución ([`reports/TestReport.html`](reports/TestReport.html))
  - Capturas de pantalla automáticas por cada escenario ([`screenshots/`](screenshots/))

---

## 🚀 Cómo Ejecutar la Aplicación y las Pruebas

### 1. Clonar el repositorio
```bash
git clone https://github.com/lizhttps/SGIbiblioteca-ProyectoFinal.git
cd SGIbiblioteca-ProyectoFinal
```

### 2. Configurar la base de datos
Verificar la cadena de conexión `SigebiDB` en `SGI.APII/appsettings.json` apuntando a tu instancia de SQL Server.

### 3. Iniciar la API y la Web (en ese orden)
```powershell
# Terminal 1 — Iniciar SGI.APII (https://localhost:7289)
dotnet run --project SGI.APII --launch-profile https

# Terminal 2 — Iniciar SGI.WEB (https://localhost:7044)
dotnet run --project SGI.WEB --launch-profile https
```

### 4. Ejecutar las pruebas automatizadas con Selenium
Crear `SGI.SeleniumTests/appsettings.Local.json` con las credenciales de un usuario `Bibliotecario`:
```json
{
  "SeleniumSettings": {
    "BaseUrl": "https://localhost:7044",
    "Browser": "Firefox",
    "Headless": false,
    "TimeoutSeconds": 10,
    "BibliotecarioEmail": "correo@ejemplo.com",
    "BibliotecarioPassword": "tu_password"
  }
}
```
Luego ejecutar:
```powershell
dotnet test SGI.SeleniumTests/SGI.SeleniumTests.csproj
```
El reporte HTML se genera automáticamente en `reports/TestReport.html` junto con las capturas en `screenshots/`.

---

## 📦 Arquitectura de `SGIbiblioteca`

| Capa | Proyecto | Descripción |
|---|---|---|
| Dominio | `SGIbiblioteca.Domain` | Entidades y contratos |
| Aplicación | `SGI.Application` | Servicios de negocio y DTOs |
| Persistencia | `SGI.Persistence` | Repositorios y `SigebiContext` (EF Core) |
| Infraestructura | `SGI.Infraestructure` / `SGI.IO` | Inyección de dependencias |
| API | `SGI.APII` | Web API REST (`https://localhost:7289/api/`) |
| Presentación | `SGI.WEB` | ASP.NET Core MVC (`https://localhost:7044`) |
| Pruebas E2E | `SGI.SeleniumTests` | Suite NUnit + Selenium WebDriver (POM) |
