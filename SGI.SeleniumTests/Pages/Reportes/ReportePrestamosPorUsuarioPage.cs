using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class ReportePrestamosPorUsuarioPage : BasePage
    {
        private static readonly By Heading = By.CssSelector("main h2");
        private static readonly By TableRows = By.CssSelector("main table tbody tr");

        public ReportePrestamosPorUsuarioPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Reporte/PrestamosPorUsuario");
            WaitVisible(Heading);
        }

        public string GetHeading() => WaitVisible(Heading).Text.Trim();

        public int GetRowCount() => Driver.FindElements(TableRows).Count;

        public bool HasTableOrEmptyState()
        {
            return Driver.FindElements(By.CssSelector("main table")).Count > 0 ||
                   Driver.PageSource.Contains("No hay datos disponibles", StringComparison.OrdinalIgnoreCase);
        }

        public bool ContainsUser(string nombreUsuario)
        {
            return Driver.FindElements(TableRows)
                .Any(r => r.Text.Contains(nombreUsuario, StringComparison.OrdinalIgnoreCase));
        }
    }
}
