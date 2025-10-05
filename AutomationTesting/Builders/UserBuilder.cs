using AutomationTesting.Models;

namespace AutomationTesting.Builders;

// реализация паттерна проектирования Builder
// для пошагового создания сложных объектов, когда объект имеет много полей (обязательных и опциональных)
public class UserBuilder
{
    private string _userName = "";
    private string _userPassword = "";
    private string _userEmail = "";

    public UserBuilder WithName(string name = "")
    {
        _userName = name;
        return this;
    }
    
    public UserBuilder WithEmail(string email = "")
    {
        _userEmail = email;
        return this;
    }

    public UserBuilder WithPassword(string password = "")
    {
        _userPassword = password;
        return this;
    }

    public User Build()
    {
        return new User(_userName, _userEmail, _userPassword);
    }
    
    /*public User Build()
    {
        return new User(_userEmail, _userPassword);
    }*/
}