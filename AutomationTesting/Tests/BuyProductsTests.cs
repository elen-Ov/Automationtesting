using AutomationTesting.Builders;
using AutomationTesting.Models;
using AutomationTesting.Pages;
using AutomationTesting.Pages.Forms;
using AutomationTesting.Utils;

namespace AutomationTesting.Tests;

public class BuyProductsTests
{
    private readonly WelcomePage _welcomePage = new WelcomePage();
    private readonly LoginForm _loginForm = new LoginForm();
    private readonly ShopPage _shopPage = new ShopPage();
    private readonly BasketPage _basketPage = new BasketPage();
    private readonly CheckoutPage _checkoutPage = new CheckoutPage();
    private readonly BillingDetailsForm _billingDetailsForm = new BillingDetailsForm();
    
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
    
        // список не пустой
        Assert.That(actualProducts, Is.Not.Empty);
        // проверяем наличие ожидаемого товара по названию и цене
        Assert.That(actualProducts.Any(p => p.ProductName == expectedProduct.ProductName && p.ProductPrice == expectedProduct.ProductPrice), 
            Is.True, $"Ожидаемый товар '{expectedProduct.ProductName}' с ценой '{expectedProduct.ProductPrice}' не найден в корзине");
        
        _basketPage.ClickProceedToCheckoutButton();
        _checkoutPage.IsCheckoutPageOpen();
        // возможно их нужно перенести в CheckoutPage
        _billingDetailsForm.ClickCountryDropDownArrow();
        _billingDetailsForm.SelectCountryDropdownByText("Belarus");
        var stringData = StringUtils.GenerateRandomString(5);
        var personalDate = new UserPersonalDataBuilder()
            .WithFirstname(stringData)
            .WithLastname(stringData)
            .WithPhone(stringData)
            .WithAddress(stringData)
            .WithCity(stringData)
            .WithState(stringData)
            .WithPostcode(stringData)
            .Build();
        _billingDetailsForm.FillBillingDetailsForm(personalDate);
        _checkoutPage.ClickPlaceOrderButton();
    }
}