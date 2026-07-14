using OpenQA.Selenium;

namespace Ciela;

[TestClass]
public sealed class SearchTests : BaseTest
{
    private const string SearchKeyword = "Хари Потър";

    [TestMethod]
    public void Search_ShouldOpenResultsPageForValidKeyword()
    {
        OpenHomePage();

        IWebElement searchInput = FindSearchInput();

        searchInput.Clear();
        searchInput.SendKeys(SearchKeyword);
        searchInput.SendKeys(Keys.Enter);

        Wait.Until(driver =>
            driver.Url.Contains(
                "catalogsearch/result",
                StringComparison.OrdinalIgnoreCase
            )
        );

        Assert.IsTrue(
            Driver.Url.Contains(
                "catalogsearch/result",
                StringComparison.OrdinalIgnoreCase
            ),
            $"The search results page was not opened. Current URL: {Driver.Url}"
        );
    }

    [TestMethod]
    public void SearchResults_ShouldContainSubmittedKeyword()
    {
        OpenHomePage();

        IWebElement searchInput = FindSearchInput();

        searchInput.Clear();
        searchInput.SendKeys(SearchKeyword);
        searchInput.SendKeys(Keys.Enter);

        Wait.Until(driver =>
            driver.PageSource.Contains(
                SearchKeyword,
                StringComparison.OrdinalIgnoreCase
            )
        );

        Assert.IsTrue(
            Driver.PageSource.Contains(
                SearchKeyword,
                StringComparison.OrdinalIgnoreCase
            ),
            $"The page does not contain the submitted keyword: {SearchKeyword}"
        );
    }

    private IWebElement FindSearchInput()
    {
        return FindVisibleElement(
            By.Id("search"),
            By.Name("q"),
            By.CssSelector("input[type='search']"),
            By.CssSelector("input[placeholder*='Търс']"),
            By.CssSelector("input[placeholder*='търс']")
        );
    }
}
