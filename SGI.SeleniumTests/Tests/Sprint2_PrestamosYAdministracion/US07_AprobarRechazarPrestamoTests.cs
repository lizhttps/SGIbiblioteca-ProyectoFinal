using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests
{
    [TestFixture]
    public class US07_AprobarRechazarPrestamoTests : BaseTest
    {
        protected override string StoryName => "US-07: Aprobar o rechazar solicitudes de préstamo como Bibliotecario";
        protected override string JiraStoryId => "SGIPF-25";

        [Test]
        [Property("JiraId", "SGIPF-25")]
        [Property("TestCode", "TC-07.1")]
        [Property("TestType", "Camino feliz")]
        public void TC07_1_AprobarYRechazarPrestamoConNotificacion()
        {
            IniciarSesionAdmin();
            var libroAprobar = CrearLibroPrueba("Libro Aprobar");
            var libroRechazar = CrearLibroPrueba("Libro Rechazar");

            var (correoEst, passEst, _) = RegistrarYLoginEstudiante("EstUS07");
            SolicitarPrestamoComoEstudiante(libroAprobar);
            SolicitarPrestamoComoEstudiante(libroRechazar);

            // Bibliotecario aprueba uno y rechaza otro
            IniciarSesionAdmin();
            var prestamos = new PrestamoIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            prestamos.Navigate();

            prestamos.ApproveLoan(libroAprobar, DateTime.Today.AddDays(5));
            Wait.Until(d => !string.IsNullOrWhiteSpace(prestamos.GetAlertSuccess()));
            Assert.That(prestamos.GetAlertSuccess(), Does.Contain("aprobado").IgnoreCase);
            Assert.That(prestamos.GetLoanStatus(libroAprobar), Does.Contain("Activo").IgnoreCase);

            prestamos.RejectLoan(libroRechazar);
            Wait.Until(d => !string.IsNullOrWhiteSpace(prestamos.GetAlertSuccess()));
            Assert.That(prestamos.GetAlertSuccess(), Does.Contain("rechazado").IgnoreCase);
            Assert.That(prestamos.GetLoanStatus(libroRechazar), Does.Contain("Rechazado").IgnoreCase);

            // Estudiante recibe ambas notificaciones
            IniciarSesionCon(correoEst, passEst);
            var notificaciones = new NotificacionPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            notificaciones.Navigate();
            Assert.IsTrue(notificaciones.HasMessageContaining("aprobado"),
                "El estudiante debe recibir notificacion de aprobacion.");
            Assert.IsTrue(notificaciones.HasMessageContaining("rechazada"),
                "El estudiante debe recibir notificacion de rechazo.");
        }

        [Test]
        [Property("JiraId", "SGIPF-25")]
        [Property("TestCode", "TC-07.2")]
        [Property("TestType", "Negativa")]
        public void TC07_2_ValidacionFechaLimiteYControlPermisos()
        {
            IniciarSesionAdmin();
            var libroFecha = CrearLibroPrueba("Libro Fecha");

            RegistrarYLoginEstudiante("EstPerm");
            SolicitarPrestamoComoEstudiante(libroFecha);

            // El estudiante no debe ver controles de Aprobar/Rechazar ni acceder a acciones de Bibliotecario
            var prestamos = new PrestamoIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            prestamos.Navigate();
            Assert.IsFalse(prestamos.HasApproveFormForBook(libroFecha),
                "Un estudiante no debe ver el formulario para aprobar.");
            Assert.IsFalse(prestamos.HasRejectFormForBook(libroFecha),
                "Un estudiante no debe ver el boton para rechazar.");

            var prestamoId = prestamos.GetPrestamoIdForBook(libroFecha);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Prestamo/Edit/{prestamoId}");
            Wait.Until(d => d.Url.Contains("/Account/AccessDenied", StringComparison.OrdinalIgnoreCase));

            // Bibliotecario intenta aprobar con fecha de hoy -> debe bloquear con mensaje
            IniciarSesionAdmin();
            prestamos.Navigate();
            prestamos.ApproveLoan(libroFecha, DateTime.Today, bypassHtml5Min: true);

            Wait.Until(d => !string.IsNullOrWhiteSpace(prestamos.GetAlertError()));
            Assert.That(prestamos.GetAlertError(),
                Does.Contain("La fecha de devolución debe ser posterior a hoy.").IgnoreCase);
            Assert.That(prestamos.GetLoanStatus(libroFecha), Does.Contain("Pendiente").IgnoreCase);
        }
    }
}
