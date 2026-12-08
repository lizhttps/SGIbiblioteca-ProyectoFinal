using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests
{
    [TestFixture]
    public class US06_PrestamoSolicitarTests : BaseTest
    {
        protected override string StoryName => "US-06: Solicitar y consultar préstamos de libros";
        protected override string JiraStoryId => "SGIPF-24";

        [Test]
        [Property("JiraId", "SGIPF-24")]
        [Property("TestCode", "TC-06.1")]
        [Property("TestType", "Camino feliz")]
        public void TC06_1_SolicitarPrestamoYNotificarBibliotecario()
        {
            IniciarSesionAdmin();
            var tituloLibro = CrearLibroPrueba("Libro Prestamo");

            RegistrarYLoginEstudiante("EstUS06");
            SolicitarPrestamoComoEstudiante(tituloLibro);

            Assert.That(Driver.PageSource, Does.Contain("Solicitud enviada").IgnoreCase);

            var prestamos = new PrestamoIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            prestamos.Navigate();
            Assert.IsTrue(prestamos.HasLoanForBook(tituloLibro), "El estudiante debe ver su solicitud pendiente.");
            Assert.That(prestamos.GetLoanStatus(tituloLibro), Does.Contain("Pendiente").IgnoreCase);

            // El bibliotecario recibe la notificacion y ve el prestamo en su listado y detalle
            IniciarSesionAdmin();
            var notificaciones = new NotificacionPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            notificaciones.Navigate();
            Assert.IsTrue(notificaciones.HasMessageContaining(tituloLibro),
                "El bibliotecario debe recibir notificacion de la solicitud.");

            prestamos.Navigate();
            Assert.IsTrue(prestamos.HasLoanForBook(tituloLibro), "El bibliotecario debe ver la solicitud pendiente.");
            prestamos.ClickDetailsForBook(tituloLibro);
            Wait.Until(d => d.Url.Contains("/Prestamo/Details/", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);
        }

        [Test]
        [Property("JiraId", "SGIPF-24")]
        [Property("TestCode", "TC-06.2")]
        [Property("TestType", "Negativa")]
        public void TC06_2_AislamientoPorRolYLibroInexistente()
        {
            // Sin sesion debe redirigir al login
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Prestamo/Index");
            Wait.Until(d => d.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase));

            // Admin crea un libro y Estudiante 1 solicita un prestamo
            IniciarSesionAdmin();
            var tituloLibro = CrearLibroPrueba("Libro Aislado");

            RegistrarYLoginEstudiante("EstUno");
            SolicitarPrestamoComoEstudiante(tituloLibro);

            var prestamos = new PrestamoIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            prestamos.Navigate();
            var prestamoIdAjeno = prestamos.GetPrestamoIdForBook(tituloLibro);

            // Estudiante 2 no debe ver el prestamo de Estudiante 1 ni poder abrir su detalle
            RegistrarYLoginEstudiante("EstDos");
            prestamos.Navigate();
            Assert.IsFalse(prestamos.HasLoanForBook(tituloLibro),
                "Un estudiante no debe ver prestamos de otro usuario.");

            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Prestamo/Details/{prestamoIdAjeno}");
            Wait.Until(d => d.Url.Contains("/Account/AccessDenied", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.Url, Does.Contain("/Account/AccessDenied").IgnoreCase);

            // Solicitar prestamo para libroId inexistente debe mostrar error controlado y volver a /Libro
            var solicitar = new PrestamoSolicitarPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            solicitar.Navigate(999999);
            Wait.Until(d => d.Url.EndsWith("/Libro", StringComparison.OrdinalIgnoreCase) ||
                            d.Url.Contains("/Libro/Index", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.PageSource, Does.Contain("No se pudo encontrar el libro solicitado.").IgnoreCase);
        }
    }
}
