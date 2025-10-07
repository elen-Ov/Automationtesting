using AutomationTesting.Builders;
using AutomationTesting.Pages;
using AutomationTesting.Pages.Forms;
using OpenQA.Selenium;
using AutomationTesting.Utils;

namespace AutomationTesting.Tests;

public class RegisterTests
{
    private readonly WelcomePage _welcomePage = new WelcomePage();
    private readonly RegisterForm _registerForm = new RegisterForm();
    protected IWebDriver Driver = BrowserUtils.Driver;
    
    [Test]
    public void RegisterUserTest()
    {
        // Arrange
        _welcomePage.OpenWelcomePage();
        // кортеж (разбивка на email и userName) или краткая запись - var (email, userName) = StringUtils.GenerateEmailAndUserName(10);
        var result = StringUtils.GenerateEmailAndUserName(10);
        string email = result.Email;     
        string userName = result.UserName;
        var user = new UserBuilder()
            .WithEmail(email)
            .WithName(userName)
            .WithPassword(StringUtils.GenerateRandomString(10))
            .Build();
        _registerForm.RegisterUser(user);
    
        // Act
        var actualUsername = _welcomePage.GetRegisteredUserName();
    
        // Assert
        Assert.That(actualUsername, Is.EqualTo(user.UserName), "Tne name of registered user and actual one are not equal");
    }
}