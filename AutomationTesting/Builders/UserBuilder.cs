using AutomationTesting.Models;

namespace AutomationTesting.Builders;

public class UserBuilder
{
    private string userName = "";
    private string userPassword = "";

    public UserBuilder WithName(string name = "")
    {
        userName = name;
        return this;
    }

    public UserBuilder WithPassword(string password = "")
    {
        userPassword = password;
        return this;
    }

    public User Build()
    {
        return new User(userName, userPassword);
    }
}