using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class UsuarioIndexPage : BasePage
    {
        private static readonly By SearchInput = By.Id("buscarUsuario");
        private static readonly By NewUsuarioButton = By.CssSelector("a[href*='/Usuario/Create']");
        private static readonly By TableRows = By.CssSelector("#tablaUsuarios tbody tr:not(#sinRegistros)");

        public UsuarioIndexPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Usuario/Index");
            WaitVisible(By.Id("tablaUsuarios"));
        }

        public void ClickNewUsuario() => WaitClickable(NewUsuarioButton).Click();

        public void Search(string text)
        {
            ClearAndType(SearchInput, text);
            var js = (IJavaScriptExecutor)Driver;
            js.ExecuteScript("document.getElementById('buscarUsuario')?.dispatchEvent(new Event('input'));");
        }

        public List<IWebElement> GetVisibleRows()
        {
            return Driver.FindElements(TableRows)
                .Where(r => r.Displayed && r.FindElements(By.CssSelector("a[href*='/Usuario/Details/']")).Count > 0)
                .ToList();
        }

        public bool IsUserVisible(string text)
        {
            return GetVisibleRows().Any(r => r.Text.Contains(text, StringComparison.OrdinalIgnoreCase));
        }

        private IWebElement GetRow(string text)
        {
            return GetVisibleRows().FirstOrDefault(r => r.Text.Contains(text, StringComparison.OrdinalIgnoreCase))
                ?? throw new NoSuchElementException($"No se encontro el usuario '{text}'.");
        }

        public void ClickDetailsForUser(string text)
        {
            var row = GetRow(text);
            row.FindElement(By.CssSelector("a[href*='/Usuario/Details/']")).Click();
        }

        public void ClickEditForUser(string text)
        {
            var row = GetRow(text);
            row.FindElement(By.CssSelector("a[href*='/Usuario/Edit/']")).Click();
        }

        public void ClickDeleteForUser(string text)
        {
            var row = GetRow(text);
            row.FindElement(By.CssSelector("a[href*='/Usuario/Delete/']")).Click();
        }
    }
}
