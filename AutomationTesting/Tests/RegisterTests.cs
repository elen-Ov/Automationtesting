using AutomationTesting.Builders;
using AutomationTesting.Pages;
using AutomationTesting.Pages.Forms;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace AutomationTesting.Tests;

public class RegisterTests
{
    private readonly WelcomePage _welcomePage = new WelcomePage();
    private readonly RegisterForm _registerForm = new RegisterForm();
    protected IWebDriver Driver = Utils.BrowserUtils.Driver;
    
    [Test]
    public void RegisterUserTest()
    {
        _welcomePage.OpenWelcomePage();
        var user = new UserBuilder()
            .WithEmail("tutu@gmail.com")//.WithEmail(Utils.StringUtils.GenerateRandomString(10) + "@gmail.com")
            .WithPassword("murLyamur@%&")//.WithPassword(Utils.StringUtils.GenerateRandomString(10))
            .Build();
        _registerForm.RegisterUser(user);
        //Thread.Sleep(2000);
        /*var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        wait.Until(ExpectedConditions.ElementToBeClickable(By.Name("register")));*/
    }
}