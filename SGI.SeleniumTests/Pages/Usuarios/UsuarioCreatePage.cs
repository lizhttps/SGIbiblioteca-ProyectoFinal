using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class UsuarioCreatePage : BasePage
    {
        private static readonly By NombreInput = By.Id("Nombre");
        private static readonly By ApellidoInput = By.Id("Apellido");
        private static readonly By CorreoInput = By.Id("Correo");
        private static readonly By TelefonoInput = By.Id("Telefono");
        private static readonly By SubmitButton = By.CssSelector("main form button[type='submit']");

        public UsuarioCreatePage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Usuario/Create");
            WaitVisible(NombreInput);
        }

        public void FillForm(string nombre, string apellido, string correo, string telefono)
        {
            ClearAndType(NombreInput, nombre);
            ClearAndType(ApellidoInput, apellido);
            ClearAndType(CorreoInput, correo);
            ClearAndType(TelefonoInput, telefono);
        }

        public void Submit() => WaitClickable(SubmitButton).Click();
    }
}
