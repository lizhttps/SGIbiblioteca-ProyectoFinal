using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class ReporteIndexPage : BasePage
    {
        private static readonly By LibrosMasPrestadosLink = By.CssSelector("a[href*='/Reporte/LibrosMasPrestados']");
        private static readonly By PrestamosPorUsuarioLink = By.CssSelector("a[href*='/Reporte/PrestamosPorUsuario']");

        public ReporteIndexPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Reporte/Index");
            WaitVisible(By.CssSelector("main h2"));
        }

        public void ClickLibrosMasPrestados() => WaitClickable(LibrosMasPrestadosLink).Click();

        public void ClickPrestamosPorUsuario() => WaitClickable(PrestamosPorUsuarioLink).Click();
    }
}
