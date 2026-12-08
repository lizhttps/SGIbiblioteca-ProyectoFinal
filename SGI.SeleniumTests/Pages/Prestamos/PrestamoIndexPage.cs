using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class PrestamoIndexPage : BasePage
    {
        private static readonly By TableRows = By.CssSelector("table tbody tr");
        private static readonly By SuccessAlert = By.CssSelector(".alert-success");
        private static readonly By ErrorAlert = By.CssSelector(".alert-danger");

        public PrestamoIndexPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Prestamo/Index");
            WaitVisible(By.CssSelector("main table"));
        }

        public string GetAlertSuccess()
        {
            return string.Join(" | ", Driver.FindElements(SuccessAlert)
                .Where(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text))
                .Select(e => e.Text.Trim()));
        }

        public string GetAlertError()
        {
            return string.Join(" | ", Driver.FindElements(ErrorAlert)
                .Where(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text))
                .Select(e => e.Text.Trim()));
        }

        public List<IWebElement> GetLoanRows()
        {
            return Driver.FindElements(TableRows)
                .Where(r => r.Displayed && r.FindElements(By.CssSelector("a[href*='/Prestamo/Details/']")).Count > 0)
                .ToList();
        }

        public bool HasLoanForBook(string tituloLibro)
        {
            return GetLoanRows().Any(r => r.Text.Contains(tituloLibro, StringComparison.OrdinalIgnoreCase));
        }

        private IWebElement GetRowForBook(string tituloLibro)
        {
            return GetLoanRows().FirstOrDefault(r => r.Text.Contains(tituloLibro, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"No se encontro un prestamo para '{tituloLibro}'.");
        }

        public int GetPrestamoIdForBook(string tituloLibro)
        {
            var row = GetRowForBook(tituloLibro);
            var href = row.FindElement(By.CssSelector("a[href*='/Prestamo/Details/']")).GetDomAttribute("href") ?? string.Empty;
            var segment = href.TrimEnd('/').Split('/').LastOrDefault();
            return int.TryParse(segment, out var id)
                ? id
                : throw new InvalidOperationException($"No se pudo extraer el ID de prestamo desde '{href}'.");
        }

        public string GetLoanStatus(string tituloLibro)
        {
            var row = GetRowForBook(tituloLibro);
            var badges = row.FindElements(By.CssSelector("td:nth-last-child(2) .badge"));
            return badges.Count > 0 ? badges[0].Text.Trim() : string.Empty;
        }

        public bool HasApproveFormForBook(string tituloLibro)
        {
            var row = GetRowForBook(tituloLibro);
            return row.FindElements(By.CssSelector("form[action*='/Prestamo/Aprobar']")).Count > 0;
        }

        public bool HasRejectFormForBook(string tituloLibro)
        {
            var row = GetRowForBook(tituloLibro);
            return row.FindElements(By.CssSelector("form[action*='/Prestamo/Rechazar']")).Count > 0;
        }

        public void ClickDetailsForBook(string tituloLibro)
        {
            var row = GetRowForBook(tituloLibro);
            row.FindElement(By.CssSelector("a[href*='/Prestamo/Details/']")).Click();
        }

        public void ApproveLoan(string tituloLibro, DateTime fechaDevolucion, bool bypassHtml5Min = false)
        {
            var row = GetRowForBook(tituloLibro);
            var form = row.FindElement(By.CssSelector("form[action*='/Prestamo/Aprobar']"));
            var dateInput = form.FindElement(By.CssSelector("input[name='fechaDevolucion']"));

            var js = (IJavaScriptExecutor)Driver;
            if (bypassHtml5Min)
            {
                js.ExecuteScript("arguments[0].removeAttribute('min');", dateInput);
            }
            js.ExecuteScript("arguments[0].value = arguments[1];", dateInput, fechaDevolucion.ToString("yyyy-MM-dd"));

            form.FindElement(By.CssSelector("button[type='submit']")).Click();
        }

        public void RejectLoan(string tituloLibro)
        {
            var row = GetRowForBook(tituloLibro);
            row.FindElement(By.CssSelector("form[action*='/Prestamo/Rechazar'] button[type='submit']")).Click();
        }

        public void ClickDevueltoForBook(string tituloLibro)
        {
            var row = GetRowForBook(tituloLibro);
            row.FindElement(By.CssSelector("a[href*='/Devolucion/Create']")).Click();
        }

        public void ClickPenalizarForBook(string tituloLibro)
        {
            var row = GetRowForBook(tituloLibro);
            row.FindElement(By.CssSelector("a[href*='/Penalizacion/Create']")).Click();
        }
    }
}
