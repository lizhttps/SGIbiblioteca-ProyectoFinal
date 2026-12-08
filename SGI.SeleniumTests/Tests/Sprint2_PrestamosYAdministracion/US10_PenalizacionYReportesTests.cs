using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests
{
    [TestFixture]
    public class US10_PenalizacionYReportesTests : BaseTest
    {
        protected override string StoryName => "US-10: Gestionar penalizaciones y consultar reportes bibliotecarios";
        protected override string JiraStoryId => "SGIPF-28";

        [Test]
        [Property("JiraId", "SGIPF-28")]
        [Property("TestCode", "TC-10.1")]
        [Property("TestType", "Camino feliz")]
        public void TC10_1_RegistrarPenalizacionNotificarYCerrarPrestamo()
        {
            IniciarSesionAdmin();
            var tituloLibro = CrearLibroPrueba("Libro Penalizar");

            var (correoEst, passEst, _) = RegistrarYLoginEstudiante("EstUS10");
            SolicitarPrestamoComoEstudiante(tituloLibro);

            IniciarSesionAdmin();
            var prestamos = new PrestamoIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            prestamos.Navigate();
            prestamos.ApproveLoan(tituloLibro, DateTime.Today.AddDays(3));
            Wait.Until(d => prestamos.GetLoanStatus(tituloLibro).Contains("Activo", StringComparison.OrdinalIgnoreCase));

            // Abrir Penalizar desde el prestamo activo para vincular prestamoId
            prestamos.ClickPenalizarForBook(tituloLibro);

            var motivo = $"Retraso entrega {DateTime.Now:yyyyMMddHHmmssfff}";
            var penaCreate = new PenalizacionCreatePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            penaCreate.FillForm(motivo, "150.00");
            penaCreate.Submit();

            // Redirige a /Prestamo y el prestamo vinculado se marca como Devuelto (desaparece de activos)
            Wait.Until(d => d.Url.Contains("/Prestamo", StringComparison.OrdinalIgnoreCase));
            Assert.IsFalse(prestamos.HasLoanForBook(tituloLibro),
                "El prestamo vinculado a la penalizacion debe cerrarse como Devuelto.");

            // Verificar en el listado de Penalizaciones
            var penas = new PenalizacionIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            penas.Navigate();
            Assert.IsTrue(penas.HasPenalizacionWithMotivo(motivo),
                "La penalizacion registrada debe aparecer en /Penalizacion/Index.");

            // Verificar notificacion automatica al estudiante
            IniciarSesionCon(correoEst, passEst);
            var notificaciones = new NotificacionPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            notificaciones.Navigate();
            Assert.IsTrue(notificaciones.HasMessageContaining(motivo),
                "El estudiante debe recibir notificacion de la penalizacion con su motivo.");
        }

        [Test]
        [Property("JiraId", "SGIPF-28")]
        [Property("TestCode", "TC-10.2")]
        [Property("TestType", "Negativa")]
        public void TC10_2_ReportesBibliotecariosYControlAcceso()
        {
            // Usuario sin rol Bibliotecario no puede acceder a /Penalizacion ni a /Reporte
            RegistrarYLoginEstudiante("EstRep");
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Penalizacion/Index");
            Wait.Until(d => d.Url.Contains("/Account/AccessDenied", StringComparison.OrdinalIgnoreCase));

            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Reporte/Index");
            Wait.Until(d => d.Url.Contains("/Account/AccessDenied", StringComparison.OrdinalIgnoreCase));

            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Reporte/LibrosMasPrestados");
            Wait.Until(d => d.Url.Contains("/Account/AccessDenied", StringComparison.OrdinalIgnoreCase));

            // Bibliotecario verifica ID inexistente en Penalizacion y genera ambos reportes
            IniciarSesionAdmin();

            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Penalizacion/Details/999999");
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Penalizacion/Edit/999999");
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Penalizacion/Delete/999999");
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);

            var reporteIndex = new ReporteIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            reporteIndex.Navigate();
            reporteIndex.ClickLibrosMasPrestados();

            var masPrestados = new ReporteLibrosMasPrestadosPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            Wait.Until(d => d.Url.Contains("/Reporte/LibrosMasPrestados", StringComparison.OrdinalIgnoreCase));
            Assert.That(masPrestados.GetHeading(), Does.Contain("Libros más prestados").IgnoreCase);
            Assert.IsTrue(masPrestados.HasTableOrEmptyState());
            Assert.LessOrEqual(masPrestados.GetRowCount(), 20, "El reporte debe mostrar como maximo el top 20.");

            var porUsuario = new ReportePrestamosPorUsuarioPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            porUsuario.Navigate();
            Assert.That(porUsuario.GetHeading(), Does.Contain("Préstamos por usuario").IgnoreCase);
            Assert.IsTrue(porUsuario.HasTableOrEmptyState());
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);
        }
    }
}
