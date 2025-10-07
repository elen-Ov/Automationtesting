using AutomationTesting.SeleniumFramework;
using OpenQA.Selenium;

namespace AutomationTesting.Pages;

public class ShopPage : BasePage
{
    private readonly By _shopPageLabelLocator = By.XPath("//div[@id='content']//nav[contains(text(),'Shop')]");
    private readonly string _productNameLocator = "//a/h3[text()='{0}']";
    private readonly string _addToBasketButtonLocator = "//a/h3[text()='{0}']//following::a[text() ='Add to basket']";
    private readonly string _viewBasketButtonLocator = "//a/h3[text()='{0}']//following::a[@title='View Basket']";
    
    
    //свойство с геттером (expression-bodied property)
    public InputElement ShopLocator => new InputElement(_shopPageLabelLocator);
    
    public bool IsShopLabelPresentOnPage()
    {
        bool state = ShopLocator.IsDisplayed();
        return state;
    }
    
    public bool IsProductPresentOnPage(string productName)
    {
        string name = string.Format(_productNameLocator, productName);
        // создаем By
        By specificProductLocator = By.XPath(name);
        // проверяем отображается ли элемент
        bool state = new InputElement(specificProductLocator).IsDisplayed();
        return state;
    }
    
    public void ClickAddToBasketButton(string productName)
    {
        string addToBasketButton = string.Format(_addToBasketButtonLocator, productName);
        By buttonLocator = By.XPath(addToBasketButton);
        ButtonElement button = new ButtonElement(buttonLocator);
        button.ClickIfEnabled();
    }

    public BasketPage ClickViewBasketButton(string productName)
    {
        string viewButton = string.Format(_viewBasketButtonLocator, productName);
        By buttonLocator = By.XPath(viewButton);
        ButtonElement button = new ButtonElement(buttonLocator);
        button.ClickIfEnabled();
        return new BasketPage();
    }
}