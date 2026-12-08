using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class PenalizacionCreatePage : BasePage
    {
        private static readonly By UsuarioIdInput = By.Id("UsuarioId");
        private static readonly By MotivoInput = By.Id("Motivo");
        private static readonly By MontoInput = By.Id("Monto");
        private static readonly By SubmitButton = By.CssSelector("main form button[type='submit']");

        public PenalizacionCreatePage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Penalizacion/Create");
            WaitVisible(MotivoInput);
        }

        public void FillForm(string motivo, string monto, int? usuarioId = null)
        {
            WaitVisible(MotivoInput);
            if (usuarioId.HasValue)
            {
                var userInputs = Driver.FindElements(UsuarioIdInput);
                if (userInputs.Count > 0 && userInputs[0].GetDomAttribute("type") != "hidden")
                {
                    ClearAndType(UsuarioIdInput, usuarioId.Value.ToString());
                }
            }

            ClearAndType(MotivoInput, motivo);
            ClearAndType(MontoInput, monto);
        }

        public void Submit() => WaitClickable(SubmitButton).Click();
    }
}
