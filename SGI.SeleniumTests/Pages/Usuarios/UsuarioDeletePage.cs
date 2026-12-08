using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class UsuarioDeletePage : BasePage
    {
        private static readonly By ConfirmationHeading = By.CssSelector("main h3");
        private static readonly By ConfirmDeleteButton = By.CssSelector("main form button[type='submit']");

        public UsuarioDeletePage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void NavigateById(int id)
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Usuario/Delete/{id}");
        }

        public bool IsConfirmationHeadingVisible()
        {
            var headings = Driver.FindElements(ConfirmationHeading);
            return headings.Count > 0 && headings[0].Text.Contains("Eliminar", StringComparison.OrdinalIgnoreCase);
        }

        public void ConfirmDelete() => WaitClickable(ConfirmDeleteButton).Click();
    }
}
