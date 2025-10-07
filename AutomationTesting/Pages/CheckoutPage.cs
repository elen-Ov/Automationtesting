using AutomationTesting.SeleniumFramework;
using OpenQA.Selenium;

namespace AutomationTesting.Pages;

public class CheckoutPage : BasePage
{
    private readonly By _placeOrderButtonLocator = By.Id("place_order");
    
    private ButtonElement PlaceOrderButton => new ButtonElement(_placeOrderButtonLocator);

    public bool IsCheckoutPageOpen()
    {
        return PlaceOrderButton.IsDisplayed();
    }

    public void ClickPlaceOrderButton()
    {
        PlaceOrderButton.ClickIfEnabled(); // дописать экземпляр странички
    }
}