using SGI.SeleniumTests.Pages;

namespace SGI.SeleniumTests.Tests
{
    [TestFixture]
    public class US09_UsuarioCrudTests : BaseTest
    {
        protected override string StoryName => "US-09: Gestionar usuarios del sistema como Bibliotecario";
        protected override string JiraStoryId => "SGIPF-27";

        [Test]
        [Property("JiraId", "SGIPF-27")]
        [Property("TestCode", "TC-09.1")]
        [Property("TestType", "Camino feliz")]
        public void TC09_1_CrudCompletoUsuario()
        {
            IniciarSesionAdmin();

            var marca = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            var nombre = $"User{marca.Substring(marca.Length - 6)}";
            var apellido = "Selenium";
            var correo = $"usr.{marca}@test.com";
            var telefono = "8095550101";

            // Crear
            var usuarios = new UsuarioIndexPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            usuarios.Navigate();
            usuarios.ClickNewUsuario();

            var crear = new UsuarioCreatePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            crear.FillForm(nombre, apellido, correo, telefono);
            crear.Submit();

            Wait.Until(d => d.Url.EndsWith("/Usuario", StringComparison.OrdinalIgnoreCase) ||
                            d.Url.Contains("/Usuario/Index", StringComparison.OrdinalIgnoreCase));

            usuarios.Search(correo);
            Assert.IsTrue(usuarios.IsUserVisible(correo), "El usuario creado debe aparecer en el listado.");

            // Detalle
            usuarios.ClickDetailsForUser(correo);
            Wait.Until(d => d.Url.Contains("/Usuario/Details/", StringComparison.OrdinalIgnoreCase));
            Assert.That(Driver.PageSource, Does.Contain(correo).IgnoreCase);

            // Editar
            usuarios.Navigate();
            usuarios.Search(correo);
            usuarios.ClickEditForUser(correo);

            var nombreEditado = $"Editado{marca.Substring(marca.Length - 6)}";
            var editar = new UsuarioEditPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            Wait.Until(d => editar.IsFormLoaded());
            editar.FillForm(nombreEditado, apellido, correo, "8095550202");
            editar.Submit();

            Wait.Until(d => d.Url.EndsWith("/Usuario", StringComparison.OrdinalIgnoreCase) ||
                            d.Url.Contains("/Usuario/Index", StringComparison.OrdinalIgnoreCase));

            usuarios.Search(correo);
            Assert.IsTrue(usuarios.IsUserVisible(nombreEditado), "El nombre actualizado debe reflejarse en el listado.");

            // Deshabilitar / Eliminar
            usuarios.ClickDeleteForUser(correo);
            var eliminar = new UsuarioDeletePage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            Assert.IsTrue(eliminar.IsConfirmationHeadingVisible(), "Debe mostrar confirmacion de eliminacion.");
            eliminar.ConfirmDelete();

            Wait.Until(d => d.Url.EndsWith("/Usuario", StringComparison.OrdinalIgnoreCase) ||
                            d.Url.Contains("/Usuario/Index", StringComparison.OrdinalIgnoreCase));

            usuarios.Search(correo);
            Assert.IsFalse(usuarios.IsUserVisible(correo), "El usuario deshabilitado ya no debe aparecer activo.");
        }

        [Test]
        [Property("JiraId", "SGIPF-27")]
        [Property("TestCode", "TC-09.2")]
        [Property("TestType", "Negativa")]
        public void TC09_2_ControlAccesoYIdInexistente()
        {
            // Sin sesion redirige a Login
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Usuario/Index");
            Wait.Until(d => d.Url.Contains("/Account/Login", StringComparison.OrdinalIgnoreCase));

            // Rol distinto a Bibliotecario recibe AccessDenied
            RegistrarYLoginEstudiante("EstUS09");
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Usuario/Index");
            Wait.Until(d => d.Url.Contains("/Account/AccessDenied", StringComparison.OrdinalIgnoreCase));

            // Bibliotecario consulta y edita ID inexistente sin HTTP 500
            IniciarSesionAdmin();
            Driver.Navigate().GoToUrl($"{Settings.BaseUrl}/Usuario/Details/999999");
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);

            var editar = new UsuarioEditPage(Driver, Settings.BaseUrl, Settings.TimeoutSeconds);
            editar.NavigateById(999999);
            Assert.IsFalse(editar.IsFormLoaded(), "Un ID inexistente no debe abrir el formulario de edicion.");
            Assert.That(Driver.PageSource, Does.Not.Contain("HTTP ERROR 500").IgnoreCase);
        }
    }
}
