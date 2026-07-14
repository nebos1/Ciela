using OpenQA.Selenium;

namespace Ciela;

[TestClass]
public sealed class HomePageTests : BaseTest
{
    [TestMethod]
    public void HomePage_ShouldLoadSuccessfully()
    {
        OpenHomePage();

        Uri currentUri = new(Driver.Url);

        Assert.IsTrue(
            currentUri.Host.Contains(
                "ciela.com",
                StringComparison.OrdinalIgnoreCase
            ),
            $"Unexpected URL: {Driver.Url}"
        );

        StringAssert.Contains(
            Driver.Title.ToUpperInvariant(),
            "СИЕЛА",
            $"Unexpected page title: {Driver.Title}"
        );
    }

    [TestMethod]
    public void MainNavigation_ShouldContainAtLeastOneExpectedCategory()
    {
        OpenHomePage();

        string[] expectedCategories =
        [
            "Книги",
            "Учебници",
            "Музика",
            "Филми",
            "Е-Книги",
            "Подаръци"
        ];

        IWebElement? categoryLink = expectedCategories
            .SelectMany(categoryName =>
                Driver.FindElements(By.LinkText(categoryName))
            )
            .FirstOrDefault(e => e.Displayed && e.Enabled);

        Assert.IsNotNull(
            categoryLink,
            "None of the expected top-level categories are currently visible."
        );

        string? href = categoryLink.GetAttribute("href");

        Assert.IsTrue(
            Uri.TryCreate(href, UriKind.Absolute, out Uri? categoryUri),
            $"The category link has an invalid href: {href}"
        );

        Assert.IsTrue(
            categoryUri!.Host.Contains(
                "ciela.com",
                StringComparison.OrdinalIgnoreCase
            ),
            $"The category points to an unexpected domain: {href}"
        );
    }
}
