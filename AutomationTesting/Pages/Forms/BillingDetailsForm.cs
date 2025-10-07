using AutomationTesting.Models;
using AutomationTesting.SeleniumFramework;
using OpenQA.Selenium;

namespace AutomationTesting.Pages.Forms;

public class BillingDetailsForm : BasePage
{
    private readonly By _firstNameLocator = By.Id("billing_first_name");
    private readonly By _lastNameLocator = By.Id("billing_last_name");
    private readonly By _emailLocator = By.Id("billing_email");
    private readonly By _phoneLocator = By.Id("billing_phone");
    private readonly By _countryArrowDropDownLocator = By.XPath("//div[@id='s2id_billing_country']/following::b[@role='presentation']"); // //*[@id="s2id_billing_country"]/a/span[2]/b
    private readonly By _countryDropDownLocator = By.Id("select2-results-1");
    private readonly By _countryDropDownOptionsLocator = By.TagName("li"); //By.XPath("//span[@class='select2-match']");
    private readonly By _addressLocator = By.Id("billing_address_1");
    private readonly By _cityLocator = By.Id("billing_city");
    private readonly By _stateLocator = By.Id("billing_state");
    private readonly By _postcodeLocator = By.Id("billing_postcode");
    
    public InputElement FirstNameFieldInput => new InputElement(_firstNameLocator);
    public InputElement LastNameFieldInput => new InputElement(_lastNameLocator);
    public InputElement EmailFieldInput => new InputElement(_emailLocator); // ???
    public InputElement PhoneFieldInput => new InputElement(_phoneLocator);
    public InputElement AddressFieldInput => new InputElement(_addressLocator);
    public InputElement CityFieldInput => new InputElement(_cityLocator);
    public InputElement StateFieldInput => new InputElement(_stateLocator);
    public InputElement PostcodeFieldInput => new InputElement(_postcodeLocator);
    public ButtonElement CountryDropdown => new ButtonElement(_countryArrowDropDownLocator);

    public void ClickCountryDropDownArrow()
    {
        CountryDropdown.ClickIfEnabled();
    }
    public void SelectCountryDropdownByText(string country)
    {
        var countryField = Driver.FindElement(_countryDropDownLocator);
        var countriesList= countryField.FindElements(_countryDropDownOptionsLocator);
        var selectedCountry = countriesList.FirstOrDefault(c => c.Text.Equals
            (country, StringComparison.InvariantCultureIgnoreCase));
        selectedCountry?.Click();
    }

    public void FillBillingDetailsForm(UserPersonalData userData)
    {
        FirstNameFieldInput.SetUpText(userData.FirstName);
        LastNameFieldInput.SetUpText(userData.LastName);
        //EmailFieldInput.SetUpText(userData.Email); // автозаполнение
        PhoneFieldInput.SetUpText(userData.Phone);
        //ClickCountryDropDownArrow();
        //SelectCountryDropdownByText("Belarus");
        AddressFieldInput.SetUpText(userData.Address);
        CityFieldInput.SetUpText(userData.City);
        StateFieldInput.SetUpText(userData.State);
        PostcodeFieldInput.SetUpText(userData.Postcode);
    }
}