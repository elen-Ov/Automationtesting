using OpenQA.Selenium;

namespace AutomationTesting.SeleniumFramework;

// ButtonElement — специализированная обёртка для кнопок
public class ButtonElement : BaseElement
{
    // Конструктор:
    // Принимает locator (локатор для поиска элемента, например, By.Id("submit")).
    // Опциональный параметр timeOutSeconds (таймаут ожидания, по умолчанию 10 секунд).
    // Вызывает конструктор базового класса BaseElement, передавая параметры
    public ButtonElement(By locator, int timeOutSeconds = 10) : base(locator, timeOutSeconds) { }

    // Метод для клика по кнопке, но только если она включена
    public void ClickIfEnabled()
    {
        if (IsEnabled())
        {
            ClickElement(); // метод из BaseElement, который ждёт готовности и кликает
        }
    }
}

// Пример:
/*// Найти кнопку по ID
var submitButton = new ButtonElement(By.Id("submit"));

// Кликнуть, только если кнопка включена
submitButton.ClickIfEnabled();*/
