# 📚 SGIbiblioteca — Proyecto Final (Programación III)

Sistema de Gestión Integral de Biblioteca (**SGIbiblioteca**) desarrollado en **ASP.NET Core 8**, implementado bajo metodología **Agile-Scrum** junto con su suite de **pruebas automatizadas con Selenium WebDriver** para el **Proyecto Final de Programación III (ITLA)**.

---

## 🎯 Descripción del Sistema

**SGIbiblioteca** es una plataforma web y API REST orientada a automatizar los procesos principales de una biblioteca institucional, permitiendo administrar usuarios, catálogo de libros, préstamos, devoluciones, penalizaciones, notificaciones y reportes.

### Módulos del Sistema
- **Autenticación y Roles (`Account`):** Inicio/cierre de sesión con *Cookie Authentication* y control de acceso por roles (`Bibliotecario`, `Estudiante`, `Docente`).
- **Gestión de Libros (`Libro`):** Registro, consulta, detalle, edición y eliminación del catálogo e inventario.
- **Gestión de Préstamos (`Prestamo`):** Registro y seguimiento de préstamos de ejemplares.
- **Gestión de Devoluciones (`Devolucion`):** Control de retorno de libros y actualización de inventario.
- **Penalizaciones (`Penalizacion`):** Administración de sanciones por retrasos o incumplimientos.
- **Notificaciones (`Notificacion`):** Gestión de avisos y alertas para los usuarios.
- **Gestión de Usuarios (`Usuario`):** Administración de usuarios del sistema.
- **Reportes (`Reporte`):** Generación de vistas de reporte del sistema.

---

## 🛠️ Tecnologías Utilizadas

- **Framework:** .NET 8 (ASP.NET Core 8 MVC + Web API REST)
- **ORM y Base de Datos:** Entity Framework Core 8 + SQL Server (`SigebiDB`)
- **Frontend:** Razor Views, Bootstrap, jQuery
- **Pruebas Automatizadas:** Selenium WebDriver (patrón *Page Object Model*)
- **Gestión Ágil:** Agile-Scrum

---

## 📦 Arquitectura de la Solución (`SGIbiblioteca.sln`)

| Capa | Proyecto | Descripción |
|---|---|---|
| Dominio | `SGIbiblioteca.Domain` | Entidades de negocio, interfaces y contratos de repositorio |
| Aplicación | `SGI.Application` | Servicios de negocio y DTOs |
| Persistencia | `SGI.Persistence` | Repositorios y `SigebiContext` (Entity Framework Core) |
| Infraestructura | `SGI.Infraestructure` / `SGI.IO` | Servicios externos e inyección de dependencias (`SGI.IOC`) |
| API REST | `SGI.APII` | Web API REST (`https://localhost:7289/api/`) |
| Presentación | `SGI.WEB` | Aplicación web ASP.NET Core MVC (`https://localhost:7044`) |
| Pruebas E2E | `SGI.SeleniumTests` | Pruebas automatizadas de interfaz con Selenium WebDriver |

---

## 🧪 Pruebas Automatizadas (`SGI.SeleniumTests`)

Las pruebas automatizadas están implementadas en C# utilizando **Selenium WebDriver** bajo el patrón **Page Object Model (POM)**:

- **`Pages/`:** Clases de mapeo de páginas (`LoginPage`, `LibroIndexPage`, `LibroCreatePage`, `LibroDetailsPage`, `LibroEditPage`, `LibroDeletePage`).
- **`Tests/`:** Casos de prueba automatizados por historia de usuario (caminos felices, pruebas negativas y pruebas de límites).
- **`Utils/`:** Fábrica de navegador (`DriverFactory`), captura de pantallas (`ScreenshotHelper`) y generación automática de reporte HTML (`HtmlReportGenerator`).

### Evidencias Generadas
Al ejecutar la suite de pruebas se generan automáticamente:
- Reporte HTML de ejecución en `reports/TestReport.html`
- Capturas de pantalla por escenario en `screenshots/`

---

## 🚀 Cómo Ejecutar el Proyecto y las Pruebas

### 1. Clonar el repositorio
```bash
git clone https://github.com/lizhttps/SGIbiblioteca-ProyectoFinal.git
cd SGIbiblioteca-ProyectoFinal
```

### 2. Configurar la base de datos
Verifica la cadena de conexión `SigebiDB` en `SGI.APII/appsettings.json` apuntando a tu instancia de SQL Server.

### 3. Iniciar la API y la Aplicación Web (en terminales separadas)
```powershell
# Terminal 1 — Iniciar SGI.APII (https://localhost:7289)
dotnet run --project SGI.APII --launch-profile https

# Terminal 2 — Iniciar SGI.WEB (https://localhost:7044)
dotnet run --project SGI.WEB --launch-profile https
```

### 4. Configurar credenciales y ejecutar las pruebas automatizadas
Crea el archivo `SGI.SeleniumTests/appsettings.Local.json` con las credenciales de un usuario `Bibliotecario` válido:
```json
{
  "SeleniumSettings": {
    "BibliotecarioEmail": "correo@ejemplo.com",
    "BibliotecarioPassword": "tu_password"
  }
}
```

Con la API y la Web en ejecución, corre la suite de Selenium desde la raíz del proyecto:
```powershell
dotnet test SGI.SeleniumTests/SGI.SeleniumTests.csproj
```
