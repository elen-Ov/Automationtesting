using AutomationTesting.Builders;
using AutomationTesting.Models;
using AutomationTesting.Pages;
using AutomationTesting.Pages.Forms;

namespace AutomationTesting.Tests;

public class BuyProductsTests
{
    private readonly WelcomePage _welcomePage = new WelcomePage();
    private readonly LoginForm _loginForm = new LoginForm();
    private readonly ShopPage _shopPage = new ShopPage();
    private readonly BasketPage _basketPage = new BasketPage();
    
    [Test]
    public void BuyProductTest()
    {
        _welcomePage.OpenWelcomePage();
        var user = new UserBuilder()
            .WithName("test_user333@gmai.com")
            .WithPassword("wecvFr@%&")
            .Build();
        _loginForm.LoginUser(user);
        _welcomePage.ClickShopButton();
       
        _shopPage.IsShopLabelPresentOnPage();
        _shopPage.IsProductPresentOnPage("HTML5 Forms");
        _shopPage.ClickAddToBasketButton("HTML5 Forms");
        _shopPage.ClickViewBasketButton("HTML5 Forms");
        _basketPage.IsBasketPageOpen();
        var expectedProduct = new Product("HTML5 Forms", "₹280.00");
        _basketPage.IsProductPresentInBasket("HTML5 Forms");
        var actualProducts = _basketPage.GetAllProductsInBasket();
    
        // Проверяем, что список не пустой (опционально)
        Assert.That(actualProducts, Is.Not.Empty);
    
        // Проверяем наличие ожидаемого товара по названию и цене
        Assert.That(actualProducts.Any(p => p.ProductName == expectedProduct.ProductName && p.ProductPrice == expectedProduct.ProductPrice), 
            Is.True, $"Ожидаемый товар '{expectedProduct.ProductName}' с ценой '{expectedProduct.ProductPrice}' не найден в корзине");
    }
}