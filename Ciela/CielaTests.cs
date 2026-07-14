using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Ciela;

[TestClass]
public sealed class CielaTests
{
    [TestMethod]
    public void CielaHomePage_ShouldOpenSuccessfully()
    {
        IWebDriver driver = new ChromeDriver();

        try
        {
            driver.Manage().Window.Maximize();

            driver.Navigate().GoToUrl("https://ciela.com/");

            Assert.IsGreaterThan(
0,
                driver.Title.Length, "Страницата няма заглавие."
            );
        }
        finally
        {
            driver.Quit();
        }
    }
}