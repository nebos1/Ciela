using OpenQA.Selenium;

namespace Ciela;

[TestClass]
public sealed class NavigationTests : BaseTest
{
    [TestMethod]
    public void BooksCategory_ShouldHaveCorrectDestination()
    {
        OpenHomePage();

        IWebElement booksLink = FindVisibleElement(
            By.LinkText("Книги")
        );

        string? href = booksLink.GetAttribute("href");

        Assert.IsFalse(
            string.IsNullOrWhiteSpace(href),
            "The Books category does not have an href attribute."
        );

        Assert.IsTrue(
            href!.Contains(
                "/knigi",
                StringComparison.OrdinalIgnoreCase
            ),
            $"The Books category points to an unexpected URL: {href}"
        );
    }

    [TestMethod]
    public void BooksCategory_ShouldNavigateToBooksPage()
    {
        OpenHomePage();

        IWebElement booksLink = FindVisibleElement(
            By.LinkText("Книги")
        );

        try
        {
            booksLink.Click();
        }
        catch (ElementClickInterceptedException)
        {
            AcceptCookiesIfPresent();
            ((IJavaScriptExecutor)Driver).ExecuteScript(
                "arguments[0].click();",
                booksLink
            );
        }

        Wait.Until(driver =>
            driver.Url.Contains(
                "/knigi",
                StringComparison.OrdinalIgnoreCase
            )
        );

        Assert.IsTrue(
            Driver.Url.Contains(
                "/knigi",
                StringComparison.OrdinalIgnoreCase
            ),
            $"The browser did not navigate to the Books page. Current URL: {Driver.Url}"
        );
    }
}
