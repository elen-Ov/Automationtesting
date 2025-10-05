using OpenQA.Selenium;

namespace AutomationTesting.SeleniumFramework;

// ButtonElement — специализированная обёртка для кнопок
public class ButtonElement : BaseElement
{
    // Конструктор:
    // Вызывает конструктор базового класса BaseElement, передавая параметры
    public ButtonElement(By locator, int timeOutSeconds = 10) : base(locator, timeOutSeconds) { }
    
    public void ClickIfEnabled()
    {
        if (IsEnabled())
        {
            ClickElement(); 
        }
    }
}
