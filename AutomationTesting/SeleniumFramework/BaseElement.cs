using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutomationTesting.SeleniumFramework;

//определяет поля и конструктор, которые обеспечивают взаимодействие с веб-элементами через WebDriver
public class BaseElement  
{
    // базовый класс-обёртка для элементов в Selenium
    
    // обёртки работают с одним браузером
    protected readonly IWebDriver Driver = Utils.BrowserUtils.Driver;
    protected readonly By Locator;
    protected readonly WebDriverWait Wait;

    // конструкторы
    public BaseElement(int timeOutSeconds = 10)
    {
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeOutSeconds));
    }
    public BaseElement(By locator, int timeOutSeconds = 10)
    {
        Locator = locator;
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeOutSeconds));
    }

    // свойство Element с использованием expression-bodied member
    // Element возвращает найденный элемент на странице, но только после того, как он успешно найден (т.е. элемент появился в DOM).
    public IWebElement Element => Wait.Until(driver => driver.FindElement(Locator));
    
    public bool IsDisplayed()
    {
        // возвращает значение свойства Displayed у объекта Element
        return Element.Displayed;
    }

    public bool IsEnabled()
    {
        return Element.Enabled;
    }

    public void ClickElement()
    {
        Wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(Locator)).Click();
    }

    public void SetUpText(string text)
    {
        Element.Clear();
        Element.SendKeys(text);
    }

    public string GetText()
    {
        return Element.Text;
    }

    // принимает имя атрибута (например, "href", "value", "class") и возвращает его значение как string? (nullable string)
    public string? GetAttributeValue(string attributeName)
    {
        return Element.GetAttribute(attributeName);
    }
}