using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace Ciela;

public abstract class BaseTest
{
    protected const string BaseUrl = "https://www.ciela.com/";

    protected IWebDriver Driver { get; private set; } = null!;
    protected WebDriverWait Wait { get; private set; } = null!;

    [TestInitialize]
    public void SetUp()
    {
        ChromeOptions options = new();
        options.PageLoadStrategy = PageLoadStrategy.Eager;
        Driver = new ChromeDriver(
            ChromeDriverService.CreateDefaultService(),
            options,
            TimeSpan.FromMinutes(3)
        );
        Driver.Manage().Window.Maximize();
        Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(90);

        Wait = new WebDriverWait(
            Driver,
            TimeSpan.FromSeconds(15)
        );
    }

    [TestCleanup]
    public void TearDown()
    {
        Driver.Quit();
    }

    protected void OpenHomePage()
    {
        Driver.Navigate().GoToUrl(BaseUrl);
        Wait.Until(d => !string.IsNullOrWhiteSpace(d.Title));
        AcceptCookiesIfPresent();
    }

    protected IWebElement FindVisibleElement(params By[] locators)
    {
        return Wait.Until(driver =>
        {
            foreach (By locator in locators)
            {
                IWebElement? element = driver
                    .FindElements(locator)
                    .FirstOrDefault(e => e.Displayed && e.Enabled);

                if (element is not null)
                {
                    return element;
                }
            }

            return null;
        })!;
    }

    protected void AcceptCookiesIfPresent()
    {
        By[] acceptLocators =
        [
            By.Id("cookiescript_accept"),
            By.CssSelector("#cookiescript_injected_wrapper button#cookiescript_accept"),
            By.XPath("//button[contains(translate(., 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'),'accept')]"),
            By.XPath("//button[contains(.,'Прием')]")
        ];

        IWebElement? acceptButton = acceptLocators
            .SelectMany(locator => Driver.FindElements(locator))
            .FirstOrDefault(e => e.Displayed && e.Enabled);

        acceptButton?.Click();
    }
}
