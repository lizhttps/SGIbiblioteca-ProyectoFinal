using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class NotificacionPage : BasePage
    {
        private static readonly By NotificationCards = By.CssSelector("main .card .card-body p");

        public NotificacionPage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate()
        {
            Driver.Navigate().GoToUrl($"{BaseUrl}/Notificacion/MisNotificaciones");
            WaitVisible(By.CssSelector("main h2"));
        }

        public List<string> GetMessages()
        {
            return Driver.FindElements(NotificationCards)
                .Where(e => e.Displayed && !string.IsNullOrWhiteSpace(e.Text))
                .Select(e => e.Text.Trim())
                .ToList();
        }

        public bool HasMessageContaining(string text)
        {
            return GetMessages().Any(m => m.Contains(text, StringComparison.OrdinalIgnoreCase));
        }
    }
}
