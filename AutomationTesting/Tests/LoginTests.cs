using AutomationTesting.Builders;
using AutomationTesting.Pages;
using AutomationTesting.Pages.Forms;

namespace AutomationTesting.Tests;

public class LoginTests
{
    private readonly WelcomePage _welcomePage = new WelcomePage();
    private readonly LoginForm _loginForm = new LoginForm();
    
    [Test]
    public void LoginUserTest()
    {
        _welcomePage.OpenWelcomePage();
        var user = new UserBuilder()
            .WithName("test_user@gmai.com")
            .WithPassword("qazwsxER_123%")
            .Build();
        _loginForm.LoginUser(user);
    }
}