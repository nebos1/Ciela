using OpenQA.Selenium;

namespace Ciela;

[TestClass]
public sealed class RegistrationTests : BaseTest
{
    [TestMethod]
    public void RegistrationPage_ShouldContainRequiredFields()
    {
        OpenRegistrationPage();

        IWebElement firstNameInput = FindVisibleElement(
            By.Id("firstname"),
            By.Name("firstname")
        );

        IWebElement lastNameInput = FindVisibleElement(
            By.Id("lastname"),
            By.Name("lastname")
        );

        IWebElement emailInput = FindVisibleElement(
            By.Id("email_address"),
            By.Name("email"),
            By.CssSelector("input[type='email']")
        );

        IWebElement passwordInput = FindVisibleElement(
            By.Id("password"),
            By.Name("password"),
            By.CssSelector("input[type='password']")
        );

        Assert.IsTrue(firstNameInput.Displayed, "The first name field is not visible.");
        Assert.IsTrue(lastNameInput.Displayed, "The last name field is not visible.");
        Assert.IsTrue(emailInput.Displayed, "The email field is not visible.");
        Assert.IsTrue(passwordInput.Displayed, "The password field is not visible.");
    }

    [TestMethod]
    public void RegistrationForm_ShouldRejectInvalidEmail()
    {
        OpenRegistrationPage();

        IWebElement firstNameInput = FindVisibleElement(
            By.Id("firstname"),
            By.Name("firstname")
        );

        IWebElement lastNameInput = FindVisibleElement(
            By.Id("lastname"),
            By.Name("lastname")
        );

        IWebElement emailInput = FindVisibleElement(
            By.Id("email_address"),
            By.Name("email"),
            By.CssSelector("input[type='email']")
        );

        firstNameInput.SendKeys("Test");
        lastNameInput.SendKeys("User");
        emailInput.SendKeys("invalid-email");
        emailInput.SendKeys(Keys.Tab);

        string browserValidationMessage = Wait.Until(_ =>
        {
            string? validationMessage = emailInput.GetAttribute("validationMessage");
            return string.IsNullOrWhiteSpace(validationMessage)
                ? null
                : validationMessage;
        })!;

        Assert.IsFalse(
            string.IsNullOrWhiteSpace(browserValidationMessage),
            "The invalid email validation message is empty."
        );
    }

    private void OpenRegistrationPage()
    {
        OpenHomePage();

        const string registrationUrl = "https://www.ciela.com/customer/account/create/";
        IWebElement? registrationLink = Driver
            .FindElements(By.CssSelector("a[href*='customer/account/create']"))
            .FirstOrDefault(e => e.Displayed && e.Enabled);

        if (registrationLink is not null)
        {
            registrationLink.Click();
        }
        else
        {
            IWebElement? registrationEntry = Driver
                .FindElements(By.CssSelector(".clever-link[data-link*='customer/account/create']"))
                .FirstOrDefault(e => e.Displayed);

            if (registrationEntry is not null)
            {
                string? dataLink = registrationEntry.GetAttribute("data-link");
                Driver.Navigate().GoToUrl(
                    string.IsNullOrWhiteSpace(dataLink) ? registrationUrl : dataLink
                );
            }
            else
            {
                Driver.Navigate().GoToUrl(registrationUrl);
            }
        }

        Wait.Until(driver =>
            driver.FindElements(
                By.CssSelector(
                    "#email_address, " +
                    "input[name='email'], " +
                    "input[type='email']"
                )
            ).Any(element => element.Displayed)
        );
    }
}
