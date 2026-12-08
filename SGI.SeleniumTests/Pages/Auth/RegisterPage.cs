using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SGI.SeleniumTests.Pages
{
    public class RegisterPage : BasePage
    {
        private static readonly By NombreInput = By.Id("Nombre");
        private static readonly By ApellidoInput = By.Id("Apellido");
        private static readonly By CorreoInput = By.Id("Correo");
        private static readonly By PasswordInput = By.Id("Password");
        private static readonly By RolSelect = By.Id("Rol");
        private static readonly By SubmitButton = By.CssSelector("main form button[type='submit']");

        public RegisterPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Account/Register");
            WaitVisible(NombreInput);
        }

        public void Register(string nombre, string apellido, string correo, string password, string rol = "Estudiante")
        {
            ClearAndType(NombreInput, nombre);
            ClearAndType(ApellidoInput, apellido);
            ClearAndType(CorreoInput, correo);
            ClearAndType(PasswordInput, password);

            var select = new SelectElement(WaitVisible(RolSelect));
            select.SelectByValue(rol);

            WaitClickable(SubmitButton).Click();
        }
    }
}
