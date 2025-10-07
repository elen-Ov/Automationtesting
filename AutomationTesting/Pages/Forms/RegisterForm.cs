using AutomationTesting.Models;
using AutomationTesting.SeleniumFramework;
using OpenQA.Selenium;

namespace AutomationTesting.Pages.Forms;

public class RegisterForm : BasePage
{
    private readonly By _registerFieldEmailLocator = By.Id("reg_email");
    private readonly By _registerPasswordFieldLocator = By.Id("reg_password");
    private readonly By _registerButtonLocator = By.Name("register");
    
    public InputElement RegisterEmailFieldInput => new InputElement(_registerFieldEmailLocator);
    public InputElement RegisterPasswordFieldInput => new InputElement(_registerPasswordFieldLocator);
    //public InputElement RegisterButtonInput => new InputElement(_registerButtonLocator);
    
    // поменяла на ButtonElement для использования ClickIfEnabled()
    public ButtonElement RegisterButton => new ButtonElement(_registerButtonLocator);

    public void RegisterUser(User user)
    {
        RegisterEmailFieldInput.SetUpText(user.UserEmail);
        RegisterPasswordFieldInput.SetUpText(user.Password);
        //RegisterButtonInput.ClickElement();
        RegisterButton.WaitUntilClickable();
        RegisterButton.ClickIfEnabled();
    }
}