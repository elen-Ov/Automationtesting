using AutomationTesting.Models;
using AutomationTesting.SeleniumFramework;
using OpenQA.Selenium;
using SeleniumExtras.WaitHelpers;

namespace AutomationTesting.Pages.Forms;

public class BillingDetailsForm : BasePage
{
    private readonly By _firstNameLocator = By.Id("billing_first_name");
    private readonly By _lastNameLocator = By.Id("billing_last_name");
    private readonly By _emailLocator = By.Id("billing_email");
    private readonly By _phoneLocator = By.Id("billing_phone");
    
    private readonly By _countryArrowDropDownLocator = By.XPath("//div[@id=\"s2id_billing_country\"]/a/span[2]/b");
    private readonly By _countrySearchFieldLocator = By.Id("s2id_autogen1_search");
    private readonly By _countryDropdownNameLocator = By.XPath("//li[contains(@class, 'select2-result-selectable')]//span[@class='select2-match']");

    
    private readonly By _addressLocator = By.Id("billing_address_1");
    private readonly By _cityLocator = By.Id("billing_city");
    private readonly By _stateLocator = By.Id("billing_state");
    private readonly By _postcodeLocator = By.Id("billing_postcode");
    
    public InputElement FirstNameFieldInput => new InputElement(_firstNameLocator);
    public InputElement LastNameFieldInput => new InputElement(_lastNameLocator);
    public InputElement EmailFieldInput => new InputElement(_emailLocator); 
    public InputElement PhoneFieldInput => new InputElement(_phoneLocator);
    public InputElement AddressFieldInput => new InputElement(_addressLocator);
    public InputElement CityFieldInput => new InputElement(_cityLocator);
    public InputElement StateFieldInput => new InputElement(_stateLocator);
    public InputElement PostcodeFieldInput => new InputElement(_postcodeLocator);
    public ButtonElement CountryDropdown => new ButtonElement(_countryArrowDropDownLocator);
    public InputElement CountryFieldInput => new InputElement(_countrySearchFieldLocator);
    public ButtonElement CountryNameElement => new ButtonElement(_countryDropdownNameLocator);

    public void ClickCountryDropDownArrow()
    {
        CountryDropdown.ClickIfEnabled();
    }

    public void SelectCountryDropdownByText(string country)
    {
        ClickCountryDropDownArrow(); 
        // ввод текста в поле поиска
        var searchField = CountryFieldInput;
        searchField.SetUpText(country);
        // подтянется нужная страна
        By countryLocator = By.XPath($"//li[contains(@class, 'select2-result-selectable')]//span[@class='select2-match' and contains(text(), '{country}')]");
        var targetCountry = new ButtonElement(countryLocator); 
        targetCountry.ClickIfEnabled();
    }

    public void FillBillingDetailsForm(UserPersonalData userData)
    {
        FirstNameFieldInput.SetUpText(userData.FirstName);
        LastNameFieldInput.SetUpText(userData.LastName);
        //EmailFieldInput.SetUpText(userData.Email); // подтягивается
        PhoneFieldInput.SetUpText(userData.Phone);
        //ClickCountryDropDownArrow();
        SelectCountryDropdownByText(userData.Country); // есть страна по дефолту
        AddressFieldInput.SetUpText(userData.Address);
        CityFieldInput.SetUpText(userData.City);
        StateFieldInput.SetUpText(userData.State); // есть по дефолту
        PostcodeFieldInput.SetUpText(userData.Postcode);
    }
}