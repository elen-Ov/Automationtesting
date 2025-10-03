using AutomationTesting.SeleniumFramework;
using OpenQA.Selenium;

namespace AutomationTesting.Pages;

public class WelcomePage : BasePage
{
    public By ShopButtonLocator = By.XPath("//a[Text()='Shop']");
    
    public ButtonElement ShopButton => new ButtonElement(ShopButtonLocator);

    public void ClickShopButton()
    {
        ShopButton.ClickIfEnabled();
    }

    public void OpenPage()
    {
        BrowserUtils.OpenPage("https://practice.automationtesting.in/my-account/");
    }
}