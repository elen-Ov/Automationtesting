using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutomationTesting.SeleniumFramework;

//определяет поля и конструктор, которые обеспечивают взаимодействие с веб-элементами через WebDriver
public class BaseElement  
{
    // базовый класса-обёртки для элементов в Selenium
    // Вместо повторения кода инициализации в каждом тесте, вы создаёте экземпляр BaseElement и используете его методы (как ClickElement из полного класса)
    // Ожидания предотвращают ошибки, если элемент загружается медленно.
    // Подклассы (например, ButtonElement : BaseElement) могут наследовать эти поля и добавлять свою логику.
    
    // обёртки работают с одним браузером
    // Driver - статическое свойство которое возвращает текущий экземпляр драйвера 
    protected IWebDriver Driver = Utils.BrowserUtils.Driver;
    // Locator: объект типа By - описывает, как найти элемент на странице (например, By.Id("buttonId") или By.XPath("//button")).
    protected By Locator;
    //Wait: Экземпляр WebDriverWait (из Selenium), который используется для явных ожиданий (explicit waits). Это позволяет ждать, пока элемент станет доступным, кликабельным и т.д.
    protected WebDriverWait Wait;

    // конструктор
    // Конструктор принимает локатор (By) и опциональный таймаут в секундах (по умолчанию 10)
    public BaseElement(By locator, int timeOutSeconds = 10)
    {
        // Присваивает переданный локатор полю
        Locator = locator;
        // Создаёт объект ожидания, связанный с драйвером и заданным таймаутом. Это позволяет методам класса (например, ClickElement) ждать до 10 секунд, пока условие не выполнится
        Wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(timeOutSeconds));
    }

    // свойство Element с использованием expression-bodied member
    // Element — это "умный" геттер, который ждёт появления элемента на странице и возвращает его, когда он доступен
    
    // Свойство Element возвращает найденный элемент на странице, но только после того, как он успешно найден (т.е. элемент появился в DOM).
    // Если элемент не найден за время ожидания, будет выброшено исключение WebDriverTimeoutException.
    // Это гарантирует, что при обращении к Element вы получаете готовый к взаимодействию элемент, а не null или ошибку из-за отсутствия элемента.
    public IWebElement Element => Wait.Until(driver => driver.FindElement(Locator));

    // Находит элемент (с ожиданием)
    // Проверяет его видимость
    // Возвращает true, если элемент отображается; false — если нет.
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
    // Пример:
    // Предположим, на странице есть элемент: <a href="https://example.com" id="link">Кликни</a>.
    // var linkElement = new BaseElement(By.Id("link"));
    // Получить значение атрибута "href"
    //string? hrefValue = linkElement.GetAttributeValue("href");
    //Console.WriteLine(hrefValue);
    public string? GetAttributeValue(string attributeName)
    {
        return Element.GetAttribute(attributeName);
    }
}