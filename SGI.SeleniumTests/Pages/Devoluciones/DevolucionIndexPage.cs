using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class DevolucionIndexPage : BasePage
    {
        private static readonly By TableRows = By.CssSelector("table tbody tr");
        private static readonly By NewDevolucionButton = By.CssSelector("a[href*='/Devolucion/Create']");

        public DevolucionIndexPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Devolucion/Index");
            WaitVisible(By.CssSelector("main table"));
        }

        public void ClickNewDevolucion() => WaitClickable(NewDevolucionButton).Click();

        public List<IWebElement> GetRows()
        {
            return Driver.FindElements(TableRows)
                .Where(r => r.Displayed && r.FindElements(By.CssSelector("a[href*='/Devolucion/Details/']")).Count > 0)
                .ToList();
        }

        private IWebElement GetRowByPrestamoId(int prestamoId)
        {
            var token = $"#{prestamoId}";
            return GetRows().FirstOrDefault(r =>
            {
                var cells = r.FindElements(By.TagName("td"));
                return cells.Count > 1 && cells[1].Text.Contains(token, StringComparison.OrdinalIgnoreCase);
            }) ?? throw new NoSuchElementException($"No se encontro devolucion para el prestamo #{prestamoId}.");
        }

        public bool HasDevolucionForPrestamo(int prestamoId)
        {
            var token = $"#{prestamoId}";
            return GetRows().Any(r =>
            {
                var cells = r.FindElements(By.TagName("td"));
                return cells.Count > 1 && cells[1].Text.Contains(token, StringComparison.OrdinalIgnoreCase);
            });
        }

        public int CountDevolucionesForPrestamo(int prestamoId)
        {
            var token = $"#{prestamoId}";
            return GetRows().Count(r =>
            {
                var cells = r.FindElements(By.TagName("td"));
                return cells.Count > 1 && cells[1].Text.Contains(token, StringComparison.OrdinalIgnoreCase);
            });
        }

        public void ClickDetailsForPrestamo(int prestamoId)
        {
            var row = GetRowByPrestamoId(prestamoId);
            row.FindElement(By.CssSelector("a[href*='/Devolucion/Details/']")).Click();
        }

        public void ClickEditForPrestamo(int prestamoId)
        {
            var row = GetRowByPrestamoId(prestamoId);
            row.FindElement(By.CssSelector("a[href*='/Devolucion/Edit/']")).Click();
        }

        public void ClickDeleteForPrestamo(int prestamoId)
        {
            var row = GetRowByPrestamoId(prestamoId);
            row.FindElement(By.CssSelector("a[href*='/Devolucion/Delete/']")).Click();
        }
    }
}
