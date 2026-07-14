using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace Ciela;

[TestClass]
public sealed class MenuInteractionTests : BaseTest
{
    [TestMethod]
    public void BooksMenu_HoverShouldDisplaySubmenu()
    {
        OpenHomePage();

        (IWebElement menuItem, IWebElement submenu) = OpenBooksSubmenu();

        string displayValue = submenu.GetCssValue("display") ?? string.Empty;
        string menuClass = menuItem.GetAttribute("class") ?? string.Empty;
        bool appearsVisible = submenu.Displayed ||
                              !string.Equals(displayValue, "none", StringComparison.OrdinalIgnoreCase) ||
                              menuClass.Contains("active", StringComparison.OrdinalIgnoreCase) ||
                              menuClass.Contains("actived", StringComparison.OrdinalIgnoreCase);

        Assert.IsTrue(
            appearsVisible,
            "The Books submenu does not appear to become active after hover."
        );
    }

    [TestMethod]
    public void BooksSubmenu_ShouldContainNavigationLinks()
    {
        OpenHomePage();

        (_, IWebElement submenu) = OpenBooksSubmenu();

        IReadOnlyCollection<IWebElement> submenuLinks = submenu
            .FindElements(By.CssSelector("a[href]"))
            .Where(link =>
                !string.IsNullOrWhiteSpace(link.GetAttribute("href"))
            )
            .ToList();

        Assert.IsTrue(
            submenuLinks.Count > 0,
            "The Books submenu does not contain visible navigation links."
        );

        Assert.IsTrue(
            submenuLinks.All(link => IsCielaLink(link.GetAttribute("href"))),
            "At least one Books submenu link points outside the Ciela website."
        );
    }

    private (IWebElement menuItem, IWebElement submenu) OpenBooksSubmenu()
    {
        IWebElement booksLink = FindVisibleElement(
            By.CssSelector("a.sm_megamenu_head[href*='/knigi']"),
            By.LinkText("Книги")
        );

        IWebElement menuItem = booksLink.FindElement(
            By.XPath("./ancestor::li[1]")
        );

        Actions actions = new(Driver);
        actions.MoveToElement(booksLink).Perform();

        IWebElement submenu = Wait.Until(_ =>
        {
            return menuItem
                .FindElements(
                    By.CssSelector(
                        "div.sm-megamenu-child, ul, div[class*='submenu'], div[class*='dropdown']"
                    )
                )
                .FirstOrDefault();
        })!;

        return (menuItem, submenu);
    }

    private static bool IsCielaLink(string? href)
    {
        return Uri.TryCreate(href, UriKind.Absolute, out Uri? linkUri) &&
               linkUri.Host.Contains("ciela.com", StringComparison.OrdinalIgnoreCase);
    }
}
