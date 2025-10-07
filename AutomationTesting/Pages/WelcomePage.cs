using AutomationTesting.SeleniumFramework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace AutomationTesting.Pages;

public class WelcomePage : BasePage
{
    // By — класс Selenium для описания локаторов 
    private readonly By _shopButtonLocator = By.XPath("//a[text()='Shop']");
    private readonly By _registeredUserName = By.XPath("//p/strong");
    
    //свойство с геттером (expression-bodied property)
    public ButtonElement ShopButton => new ButtonElement(_shopButtonLocator); // каждый раз при обращении к ShopButton создаётся новый объект ButtonElement
    public InputElement UserNameInput => new InputElement(_registeredUserName);
    
    /*public void ClickShopButton()
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        wait.Until(ExpectedConditions.ElementToBeClickable(_shopButtonLocator));
        ShopButton.ClickIfEnabled();  // Теперь элемент свежий и кликабельный
    }*/
    
     // вариант на случай если первый метод не работает
     public ShopPage ClickShopButton()
    {
        int maxRetries = 3;  
        for (int i = 0; i < maxRetries; i++)
        {
            try
            {
                var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
                wait.Until(ExpectedConditions.ElementToBeClickable(_shopButtonLocator));
            
                // заново создаём элемент перед кликом
                var shopButton = new ButtonElement(_shopButtonLocator);
                shopButton.ClickIfEnabled();
                return new ShopPage();  // успешно — выходим
            }
            catch (StaleElementReferenceException)
            {
                if (i == maxRetries - 1) throw;  // если последняя попытка — выбрасываем ошибку
                // ждём немного перед следующей попыткой
                Thread.Sleep(500);
            }
        }
        return new ShopPage();
    }
    
    public void OpenWelcomePage()
    {
        Utils.BrowserUtils.OpenPage("https://practice.automationtesting.in/my-account/");
    }

    public string GetRegisteredUserName()
    {
        var userName = UserNameInput.GetText();
        return userName;
    }
}