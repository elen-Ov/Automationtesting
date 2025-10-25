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
            .WithName("Test_user_for_qa_practice@gmail.com")
            .WithPassword("qazmlpTdrfty1098&@")
            .Build();
        _loginForm.LoginUser(user);
        _welcomePage.ClickShopButton();
        // Assert
        Assert.That(_shopPage.IsShopLabelPresentOnPage(), Is.True, "Пользователь не залогинился!");
        _shopPage.IsProductPresentOnPage("HTML5 Forms");
        _shopPage.ClickAddToBasketButton("HTML5 Forms");
        _shopPage.ClickViewBasketButton("HTML5 Forms");
        _basketPage.IsBasketPageOpen();
        var expectedProduct = new Product("HTML5 Forms", "₹280.00");
        //_basketPage.IsProductPresentInBasket("HTML5 Forms");
        var actualProducts = _basketPage.GetAllProductsInBasket();
        // Assert
        Assert.That(actualProducts.Any(p => p.ProductName == expectedProduct.ProductName && p.ProductPrice == expectedProduct.ProductPrice), 
            Is.True, $"Ожидаемый товар '{expectedProduct.ProductName}' с ценой '{expectedProduct.ProductPrice}' не найден в корзине");
        _basketPage.ClickProceedToCheckoutButton();
        _checkoutPage.IsCheckoutPageOpen();
        var country = new UserPersonalData(country: "Belarus");
        _billingDetailsForm.SelectCountryDropdownByText(country.Country);
        var personalDate = new UserPersonalDataBuilder()
            .WithFirstname(StringUtils.GenerateRandomString(5))
            .WithLastname(StringUtils.GenerateRandomString(5))
            .WithPhone(StringUtils.GenerateRandomStringWithNumbers(5))
            .WithAddress(StringUtils.GenerateRandomString(5))
            .WithCountry("Belarus")
            .WithCity(StringUtils.GenerateRandomString(5))
            .WithState(StringUtils.GenerateRandomString(5))
            .WithPostcode(StringUtils.GenerateRandomStringWithNumbers(5))
            .Build();
        _billingDetailsForm.FillBillingDetailsForm(personalDate);
        _checkoutPage.ClickPlaceOrderButton();
    }
}