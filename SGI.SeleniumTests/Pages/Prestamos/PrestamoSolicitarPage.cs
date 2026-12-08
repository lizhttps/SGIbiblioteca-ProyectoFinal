using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class PrestamoSolicitarPage : BasePage
    {
        private static readonly By BookTitleHeading = By.CssSelector("main h4.fw-bold");
        private static readonly By ConfirmButton = By.CssSelector("form[action*='ConfirmarSolicitud'] button[type='submit']");
        private static readonly By CancelLink = By.CssSelector("form[action*='ConfirmarSolicitud'] a[href*='/Libro']");

        public PrestamoSolicitarPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate(int libroId)
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Prestamo/Solicitar?libroId={libroId}");
        }

        public bool IsConfirmationLoaded()
        {
            return Driver.FindElements(ConfirmButton).Count > 0;
        }

        public string GetBookTitle() => WaitVisible(BookTitleHeading).Text.Trim();

        public void ConfirmarSolicitud() => WaitClickable(ConfirmButton).Click();

        public void Cancel() => WaitClickable(CancelLink).Click();
    }
}
