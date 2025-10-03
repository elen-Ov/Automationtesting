using OpenQA.Selenium;

namespace AutomationTesting.Pages;

public abstract class BasePage
{
    public IWebDriver driver = BrowserUtils.Driver;
}