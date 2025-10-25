using AutomationTesting.Models;
using AutomationTesting.SeleniumFramework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutomationTesting.Pages;

public class BasketPage : BasePage
{
    private readonly By _basketPageLocator = By.XPath("//form[@action='https://practice.automationtesting.in/basket/']");
    private readonly string _definiteProductNameLocator = "//a[text()='{0}']";
    private readonly By _productsBasketTable = By.XPath("//table[@class='shop_table shop_table_responsive cart']//tbody/tr");
    // (.) обозначает текущий элемент, от которого начинается поиск, для ограничения области поиска
    private readonly By _productNameLocator = By.XPath(".//td[@class='product-name']");
    private readonly By _productPriceLocator = By.XPath(".//span[@class='woocommerce-Price-amount amount']");
    private readonly By _proceedToCheckoutButtonLocator = By.XPath("//a[@href='https://practice.automationtesting.in/checkout/']");
    private BaseElement BasketPageElement => new BaseElement(_basketPageLocator);
    private ButtonElement ProceedToCheckoutButtonElement => new ButtonElement(_proceedToCheckoutButtonLocator);
    
    public bool IsBasketPageOpen()
    {
        return BasketPageElement.IsDisplayed();
    }
    
    /*public bool IsProductPresentInBasket(string productName)
    {
        string name = string.Format(_definiteProductNameLocator, productName);
        // создаем By
        By specificProductLocator = By.XPath(name);
        // создаем BaseElement для локатора и используйте его метод
        var productElement = new BaseElement(specificProductLocator);
        return productElement.IsDisplayed();
    }*/
    
    public List<Product> GetAllProductsInBasket()
    {
        var products = new List<Product>();
        
        try
        {
            // ищем строки товаров в таблице корзины
            var productRows = Driver.FindElements(_productsBasketTable);
            foreach (var row in productRows)
            {
                try
                {
                    var nameElement = row.FindElement(_productNameLocator);
                    string productName = nameElement.Text.Trim();
                    // если название пустое, пропускаем строку (на случай ошибок в DOM)
                    if (string.IsNullOrEmpty(productName))
                    {
                        continue;
                    }
                    var priceElement = row.FindElement(_productPriceLocator);
                    string productPrice = priceElement.Text.Trim();
                    // если цена пустая, пропускаем
                    if (string.IsNullOrEmpty(productPrice))
                    {
                        continue;
                    }
                    // создаём объект Product и добавляем в список
                    products.Add(new Product(productName, productPrice));
                }
                catch (NoSuchElementException)
                {
                    // если элементы не найдены (например, если строка не содержит товара)
                    //Console.WriteLine("No product elements found, skip.");
                    //throw new NoSuchElementException("No such product");
                    throw new Exception("No such product");
                }
            }
        }
        catch (NoSuchElementException)
        {
            // Если таблица корзины не найдена вообще (корзина пустая), возвращаем пустой список
            //Console.WriteLine("Basket table isn't found.");
            //throw new NoSuchElementException("No such product");
            throw new Exception("Basket table isn't found.");
        }
        return products;
    }

    public CheckoutPage ClickProceedToCheckoutButton()
    {
        var button = ProceedToCheckoutButtonElement;
        button.ClickIfEnabled();
        return new CheckoutPage();
    }
}