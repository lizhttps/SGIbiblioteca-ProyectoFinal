using System.Diagnostics;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SGI.SeleniumTests.Config;
using SGI.SeleniumTests.Pages;
using SGI.SeleniumTests.Utils;

namespace SGI.SeleniumTests.Tests
{
    public abstract class BaseTest
    {
        protected IWebDriver Driver = null!;
        protected TestSettings Settings = null!;
        protected WebDriverWait Wait = null!;
        private Stopwatch _stopwatch = null!;

        protected abstract string StoryName { get; }
        protected abstract string JiraStoryId { get; }

        [SetUp]
        public void SetUp()
        {
            Settings = TestSettings.Load();
            Driver = DriverFactory.CreateDriver(Settings);
            Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(Settings.TimeoutSeconds));
            _stopwatch = Stopwatch.StartNew();
        }

        [TearDown]
        public void TearDown()
        {
            _stopwatch.Stop();
            var context = TestContext.CurrentContext;
            var status = context.Result.Outcome.Status == TestStatus.Passed ? "Passed" : "Failed";
            string? screenshotPath = null;

            try
            {
                if (Driver != null)
                {
                    screenshotPath = ScreenshotHelper.Capture(Driver, context.Test.Name);
                }
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine($"Error al tomar captura: {ex.Message}");
            }
            finally
            {
                Driver?.Quit();
                Driver?.Dispose();
            }

            var props = context.Test.Properties;
            var jiraId = props.ContainsKey("JiraId") ? props.Get("JiraId")?.ToString() ?? JiraStoryId : JiraStoryId;
            var testCode = props.ContainsKey("TestCode") ? props.Get("TestCode")?.ToString() ?? context.Test.Name : context.Test.Name;
            var testType = props.ContainsKey("TestType") ? props.Get("TestType")?.ToString() ?? "Funcional" : "Funcional";

            HtmlReportGenerator.AddResult(new TestResultEntry
            {
                Story = StoryName,
                JiraId = jiraId,
                TestCode = testCode,
                TestType = testType,
                TestName = context.Test.Name,
                Status = status,
                DurationSeconds = _stopwatch.Elapsed.TotalSeconds,
                ErrorMessage = context.Result.Message,
                ScreenshotRelativePath = screenshotPath,
                ExecutedAt = DateTime.Now
            });

            HtmlReportGenerator.GenerateReport(Settings.BaseUrl, Settings.Browser);
        }

        protected void VerificarCredenciales()
        {
            if (string.IsNullOrWhiteSpace(Settings.BibliotecarioEmail) ||
                string.IsNullOrWhiteSpace(Settings.BibliotecarioPassword))
            {
                Assert.Fail("Faltan correo o clave de Bibliotecario en appsettings.Local.json");
            }
        }

        protected void IniciarSesionAdmin()
        {
            VerificarCredenciales();
            IniciarSesionCon(Settings.BibliotecarioEmail, Settings.BibliotecarioPassword);
        }

        protected void IniciarSesionCon(string correo, string password)
        {
            CerrarSesionSiActiva();
            var login = new LoginPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            login.Navigate();
            login.Login(correo, password);
            Wait.Until(d => login.IsLogoutButtonVisible());
        }

        protected void CerrarSesionSiActiva()
        {
            var login = new LoginPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            if (login.IsLogoutButtonVisible())
            {
                login.Logout();
            }
        }

        protected (string Correo, string Password, string NombreCompleto) RegistrarYLoginEstudiante(string prefijo = "Est")
        {
            CerrarSesionSiActiva();
            var marca = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            var nombre = prefijo;
            var apellido = $"Prueba {marca.Substring(marca.Length - 6)}";
            var correo = $"{prefijo.ToLower()}.{marca}@test.com";
            const string password = "TestUser123!";

            var registro = new RegisterPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            registro.Navigate();
            registro.Register(nombre, apellido, correo, password, "Estudiante");

            var login = new LoginPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            Wait.Until(d => !d.Url.Contains("/Account/Register", StringComparison.OrdinalIgnoreCase) && login.IsOnLoginPage());

            login.Login(correo, password);
            Wait.Until(d => login.IsLogoutButtonVisible());

            return (correo, password, $"{nombre} {apellido}");
        }

        protected void SolicitarPrestamoComoEstudiante(string tituloLibro)
        {
            var catalogo = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            catalogo.Navigate();
            catalogo.Search(tituloLibro);
            catalogo.ClickSolicitarForBook(tituloLibro);

            var solicitar = new PrestamoSolicitarPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            Wait.Until(d => solicitar.IsConfirmationLoaded());
            solicitar.ConfirmarSolicitud();

            Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                            d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));
        }

        protected string CrearLibroPrueba(string prefijo = "Libro Prueba")
        {
            var marca = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            var tituloLibro = $"{prefijo} {marca}";
            var isbn = $"978-{marca.Substring(marca.Length - 10)}";

            var catalogo = new LibroIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            catalogo.Navigate();
            catalogo.ClickNewLibro();

            var formCrear = new LibroCreatePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            formCrear.FillForm(tituloLibro, "Autor Prueba", isbn, "General", 5, 3);
            formCrear.Submit();

            Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                            d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));
            return tituloLibro;
        }
    }
}
