using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class PenalizacionIndexPage : BasePage
    {
        private static readonly By TableRows = By.CssSelector("table tbody tr");
        private static readonly By NewPenalizacionButton = By.CssSelector("a[href*='/Penalizacion/Create']");

        public PenalizacionIndexPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Penalizacion/Index");
            WaitVisible(By.CssSelector("main table"));
        }

        public void ClickNewPenalizacion() => WaitClickable(NewPenalizacionButton).Click();

        public List<IWebElement> GetRows()
        {
            return Driver.FindElements(TableRows)
                .Where(r => r.Displayed && r.FindElements(By.CssSelector("a[href*='/Penalizacion/Details/']")).Count > 0)
                .ToList();
        }

        public bool HasPenalizacionWithMotivo(string motivo)
        {
            return GetRows().Any(r => r.Text.Contains(motivo, StringComparison.OrdinalIgnoreCase));
        }

        private IWebElement GetRowByMotivo(string motivo)
        {
            return GetRows().FirstOrDefault(r => r.Text.Contains(motivo, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"No se encontro penalizacion con motivo '{motivo}'.");
        }

        public void ClickDetailsByMotivo(string motivo)
        {
            GetRowByMotivo(motivo).FindElement(By.CssSelector("a[href*='/Penalizacion/Details/']")).Click();
        }

        public void ClickEditByMotivo(string motivo)
        {
            GetRowByMotivo(motivo).FindElement(By.CssSelector("a[href*='/Penalizacion/Edit/']")).Click();
        }

        public void ClickDeleteByMotivo(string motivo)
        {
            GetRowByMotivo(motivo).FindElement(By.CssSelector("a[href*='/Penalizacion/Delete/']")).Click();
        }
    }
}
