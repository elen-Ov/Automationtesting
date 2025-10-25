namespace AutomationTesting.Models;

public class UserPersonalData
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string Country { get; set; } // dropdown
    public string State { get; set; } // может быть простым полем dropdown меняется на region
    public string Postcode { get; set; }

    public UserPersonalData(string firstName, string lastName, string phone, 
        string address, string country, string city, string state, string postcode)
    {
        FirstName = firstName;
        LastName = lastName;
        //Email = email;
        Phone = phone;
        Address = address;
        City = city;
        Country = country;
        State = state;
        Postcode = postcode;
    }
    
    public UserPersonalData(string country)
    {
        Country = country;
    }
}