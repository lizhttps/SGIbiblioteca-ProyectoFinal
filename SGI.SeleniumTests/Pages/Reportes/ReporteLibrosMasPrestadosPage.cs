using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class ReporteLibrosMasPrestadosPage : BasePage
    {
        private static readonly By Heading = By.CssSelector("main h2");
        private static readonly By TableRows = By.CssSelector("main table tbody tr");

        public ReporteLibrosMasPrestadosPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Reporte/LibrosMasPrestados");
            WaitVisible(Heading);
        }

        public string GetHeading() => WaitVisible(Heading).Text.Trim();

        public int GetRowCount() => Driver.FindElements(TableRows).Count;

        public bool HasTableOrEmptyState()
        {
            return Driver.FindElements(By.CssSelector("main table")).Count > 0 ||
                   Driver.PageSource.Contains("No hay datos suficientes", StringComparison.OrdinalIgnoreCase);
        }

        public bool ContainsBook(string tituloLibro)
        {
            return Driver.FindElements(TableRows)
                .Any(r => r.Text.Contains(tituloLibro, StringComparison.OrdinalIgnoreCase));
        }
    }
}
