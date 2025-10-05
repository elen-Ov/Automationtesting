using AutomationTesting.SeleniumFramework;
using OpenQA.Selenium;

namespace AutomationTesting.Pages;

public class WelcomePage : BasePage
{
    // By — класс Selenium для описания локаторов 
    public By ShopButtonLocator = By.XPath("//a[Text()='Shop']");
    
    //свойство с геттером (expression-bodied property)
    public ButtonElement ShopButton => new ButtonElement(ShopButtonLocator); // каждый раз при обращении к ShopButton создаётся новый объект ButtonElement

    public void ClickShopButton()
    {
        ShopButton.ClickIfEnabled();
    }

    public void OpenWelcomePage()
    {
        Utils.BrowserUtils.OpenPage("https://practice.automationtesting.in/my-account/");
    }
}