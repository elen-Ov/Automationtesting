using AutomationTesting.Builders;
using AutomationTesting.Pages;
using AutomationTesting.Pages.Forms;

namespace AutomationTesting.Tests;

public class LoginTests
{
    private WelcomePage welcomePage = new WelcomePage();
    private LoginForm loginForm = new LoginForm();
    
    [Test]
    public void LoginUserTest()
    {
        welcomePage.OpenPage();
        var user = new UserBuilder()
            .WithName("test_user@gmai.com")
            .WithPassword("qazwsxER_123%")
            .Build();
        loginForm.LoginUser(user);
    }
}