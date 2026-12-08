using OpenQA.Selenium;

namespace SGI.SeleniumTests.Pages
{
    public class DevolucionCreatePage : BasePage
    {
        private static readonly By PrestamoIdInput = By.Id("PrestamoId");
        private static readonly By DevueltoATiempoCheck = By.Id("DevueltoATiempo");
        private static readonly By ObservacionesInput = By.Id("Observaciones");
        private static readonly By SubmitButton = By.CssSelector("main form input[type='submit']");

        public DevolucionCreatePage(IWebDriver driver, string baseUrl, int timeoutSeconds = 10)
            : base(driver, baseUrl, timeoutSeconds) { }

        public void Navigate(int? prestamoId = null, string? returnUrl = null)
        {
            var url = $"{BaseUrl}/Devolucion/Create";
            var query = new List<string>();
            if (prestamoId.HasValue)
                query.Add($"prestamoId={prestamoId.Value}");
            if (!string.IsNullOrWhiteSpace(returnUrl))
                query.Add($"returnUrl={Uri.EscapeDataString(returnUrl)}");

            if (query.Count > 0)
                url += "?" + string.Join("&", query);

            Driver.Navigate().GoToUrl(url);
        }

        public bool IsFormLoaded()
        {
            return Driver.FindElements(SubmitButton).Count > 0;
        }

        public void FillForm(bool devueltoATiempo, string observaciones, int? prestamoId = null)
        {
            WaitVisible(ObservacionesInput);
            if (prestamoId.HasValue)
            {
                var prestamoEl = WaitVisible(PrestamoIdInput);
                if (prestamoEl.GetDomAttribute("readonly") == null)
                {
                    ClearAndType(PrestamoIdInput, prestamoId.Value.ToString());
                }
            }

            var checkbox = WaitVisible(DevueltoATiempoCheck);
            if (checkbox.Selected != devueltoATiempo)
            {
                checkbox.Click();
            }

            ClearAndType(ObservacionesInput, observaciones);
        }

        public void Submit() => WaitClickable(SubmitButton).Click();
    }
}
