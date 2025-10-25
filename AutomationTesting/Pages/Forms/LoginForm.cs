using AutomationTesting.Models;
using AutomationTesting.SeleniumFramework;
using OpenQA.Selenium;

namespace AutomationTesting.Pages.Forms;

public class LoginForm : BasePage
{
    private readonly By _loginFieldUserLocator = By.Id("username");
    private readonly By _passwordFieldUserLocator = By.Id("password");
    private readonly By _loginButtonLocator = By.Name("login");
    
    public InputElement LoginFieldUserInput => new InputElement(_loginFieldUserLocator);
    public InputElement PasswordFieldUserInput => new InputElement(_passwordFieldUserLocator);
    public InputElement LoginButtonInput => new InputElement(_loginButtonLocator);

    public void LoginUser(User user)
    {
        LoginFieldUserInput.SetUpText(user.UserName);
        PasswordFieldUserInput.SetUpText(user.Password);
        LoginButtonInput.ClickElement();
    }
}