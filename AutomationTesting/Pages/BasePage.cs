using OpenQA.Selenium;

namespace AutomationTesting.Pages;

public abstract class BasePage
{
    public IWebDriver Driver = Utils.BrowserUtils.Driver;
}