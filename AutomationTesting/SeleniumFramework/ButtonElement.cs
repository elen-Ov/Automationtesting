using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutomationTesting.SeleniumFramework;

// ButtonElement — специализированная обёртка для кнопок
public class ButtonElement : BaseElement
{
    // конструктор:
    // вызывает конструктор базового класса BaseElement, передавая параметры
    public ButtonElement(By locator, int timeOutSeconds = 10) : base(locator, timeOutSeconds) { }
    
    public void ClickIfEnabled()
    {
        if (IsEnabled())
        {
            ClickElement(); 
        }
        else
        {
            throw new Exception("Button is not clickable");
        }
    }
    
    public void WaitUntilClickable(int timeoutSeconds = 30)
    {
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeoutSeconds));
        wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(Locator));
    }
}
