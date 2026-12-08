using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests
{
    [TestFixture]
    public class US08_DevolucionTests : BaseTest
    {
        protected override string StoryName => "US-08: Registrar la devolución de un libro prestado";
        protected override string JiraStoryId => "SGIPF-26";

        [Test]
        [Property("JiraId", "SGIPF-26")]
        [Property("TestCode", "TC-08.1")]
        [Property("TestType", "Camino feliz")]
        public void TC08_1_RegistrarDevolucionCierreYNotificacion()
        {
            IniciarSesionAdmin();
            var tituloLibro = CrearLibroPrueba("Libro Devolucion");

            var (correoEst, passEst, _) = RegistrarYLoginEstudiante("EstUS08");
            SolicitarPrestamoComoEstudiante(tituloLibro);

            IniciarSesionAdmin();
            var prestamos = new PrestamoIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            prestamos.Navigate();
            prestamos.ApproveLoan(tituloLibro, DateTime.Today.AddDays(4));
            Wait.Until(d => prestamos.GetLoanStatus(tituloLibro).Contains("Activo", StringComparison.OrdinalIgnoreCase));

            var prestamoId = prestamos.GetPrestamoIdForBook(tituloLibro);
            prestamos.ClickDevueltoForBook(tituloLibro);

            var devCreate = new DevolucionCreatePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            Wait.Until(d => devCreate.IsFormLoaded());
            devCreate.FillForm(devueltoATiempo: true, observaciones: "Libro devuelto en buen estado");
            devCreate.Submit();

            Wait.Until(d => d.Url.Contains("/Prestamo", StringComparison.OrdinalIgnoreCase));
            Assert.That(prestamos.GetAlertSuccess(), Does.Contain("Devolución registrada correctamente.").IgnoreCase);
            Assert.IsFalse(prestamos.HasLoanForBook(tituloLibro),
                "El prestamo marcado como Devuelto ya no debe aparecer como activo en /Prestamo/Index.");

            var devoluciones = new DevolucionIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            devoluciones.Navigate();
            Assert.IsTrue(devoluciones.HasDevolucionForPrestamo(prestamoId),
                "La devolucion debe aparecer en /Devolucion/Index.");

            devoluciones.ClickDetailsForPrestamo(prestamoId);
            Wait.Until(d => d.Url.Contains("/Devolucion/Details/", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);

            // El solicitante recibe notificacion de su devolucion
            IniciarSesionCon(correoEst, passEst);
            var notificaciones = new NotificacionPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            notificaciones.Navigate();
            Assert.IsTrue(notificaciones.HasMessageContaining("devolución fue registrada"),
                "El usuario debe recibir notificacion de devolucion registrada.");
        }

        [Test]
        [Property("JiraId", "SGIPF-26")]
        [Property("TestCode", "TC-08.2")]
        [Property("TestType", "Negativa")]
        public void TC08_2_BloqueoDevolucionDuplicadaYControlAcceso()
        {
            IniciarSesionAdmin();
            var tituloLibro = CrearLibroPrueba("Libro DupDev");

            RegistrarYLoginEstudiante("EstDevDup");
            SolicitarPrestamoComoEstudiante(tituloLibro);

            // Usuario sin rol Bibliotecario no tiene acceso a /Devolucion
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Devolucion/Index");
            Wait.Until(d => d.Url.Contains("/Account/AccessDenied", StringComparison.OrdinalIgnoreCase));

            // Bibliotecario aprueba y registra devolucion una vez
            IniciarSesionAdmin();
            var prestamos = new PrestamoIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            prestamos.Navigate();
            prestamos.ApproveLoan(tituloLibro, DateTime.Today.AddDays(4));
            Wait.Until(d => prestamos.GetLoanStatus(tituloLibro).Contains("Activo", StringComparison.OrdinalIgnoreCase));

            var prestamoId = prestamos.GetPrestamoIdForBook(tituloLibro);
            prestamos.ClickDevueltoForBook(tituloLibro);

            var devCreate = new DevolucionCreatePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            Wait.Until(d => devCreate.IsFormLoaded());
            devCreate.FillForm(devueltoATiempo: true, observaciones: "Primera devolucion");
            devCreate.Submit();
            Wait.Until(d => d.Url.Contains("/Prestamo", StringComparison.OrdinalIgnoreCase));

            // Intentar registrar una segunda devolucion para el mismo prestamo debe bloquearse
            devCreate.Navigate(prestamoId, "/Prestamo/Index");
            Wait.Until(d => d.Url.Contains("/Prestamo", StringComparison.OrdinalIgnoreCase));
            Wait.Until(d => !string.IsNullOrWhiteSpace(prestamos.GetAlertError()));
            Assert.That(prestamos.GetAlertError(),
                Does.Contain("Este préstamo ya fue marcado como devuelto anteriormente.").IgnoreCase);

            var devoluciones = new DevolucionIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            devoluciones.Navigate();
            Assert.That(devoluciones.CountDevolucionesForPrestamo(prestamoId), Is.EqualTo(1),
                "No debe existir mas de una devolucion para el mismo prestamo.");
        }
    }
}
