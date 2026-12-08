using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class UsuarioEditPage : BasePage
    {
        private static readonly By NombreInput = By.Id("Nombre");
        private static readonly By ApellidoInput = By.Id("Apellido");
        private static readonly By CorreoInput = By.Id("Correo");
        private static readonly By TelefonoInput = By.Id("Telefono");
        private static readonly By SubmitButton = By.CssSelector("main form button[type='submit']");

        public UsuarioEditPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void NavigateById(int id)
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Usuario/Edit/{id}");
        }

        public bool IsFormLoaded()
        {
            return Driver.FindElements(NombreInput).Count > 0;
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
