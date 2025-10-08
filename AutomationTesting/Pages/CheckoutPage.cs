using AutomationTesting.SeleniumFramework;
using OpenQA.Selenium;

namespace AutomationTesting.Pages;

public class CheckoutPage : BasePage
{
    private readonly By _placeOrderButtonLocator = By.Id("place_order");
    
    private ButtonElement PlaceOrderButton => new ButtonElement(_placeOrderButtonLocator);
    private AlertElement Alert => new AlertElement();

    public bool IsCheckoutPageOpen()
    {
        return PlaceOrderButton.IsDisplayed();
    }

    public void ClickPlaceOrderButton()
    {
        PlaceOrderButton.ClickIfEnabled(); // дописать экземпляр странички
    }

    public void DismissAlert(int timeOutSeconds = 10)
    {
        Alert.AlertDismiss();
    }

    public void AcceptAlert(int timeOutSeconds = 10)
    {
        Alert.AlertAccept();
    }
}