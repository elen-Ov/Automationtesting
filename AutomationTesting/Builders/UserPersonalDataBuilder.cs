using AutomationTesting.Models;

namespace AutomationTesting.Builders;

public class UserPersonalDataBuilder
{
    private string _firstName = "";
    private string _lastName = "";
    private string _email = ""; // подтягивается в форму 
    private string _phone = "";
    private string _address = "";
    private string _city = "";
    private string _country = ""; // есть по дефолту 
    private string _state = ""; // есть по дефолту 
    private string _postcode = "";

    public UserPersonalDataBuilder WithFirstname(string firstName = "")
    {
        _firstName = firstName;
        return this;
    }
    
    public UserPersonalDataBuilder WithLastname(string lastName = "")
    {
        _lastName = lastName;
        return this;
    }

    public UserPersonalDataBuilder WithPhone(string phone = "")
    {
        _phone = phone;
        return this;
    }

    public UserPersonalDataBuilder WithAddress(string address)
    {
        _address = address;
        return this;
    }

    public UserPersonalDataBuilder WithCountry(string country = "")
    {
        _country = country;
        return this;
    }

    public UserPersonalDataBuilder WithCity(string city = "")
    {
        _city = city;
        return this;
    }

    public UserPersonalDataBuilder WithState(string state = "")
    {
        _state = state;
        return this;
    }

    public UserPersonalDataBuilder WithPostcode(string postcode = "")
    {
        _postcode = postcode;
        return this;
    }

    public UserPersonalData Build()
    {
        return new UserPersonalData(_firstName, _lastName, _phone, _address, _country, _city, _state, _postcode);
    }
}