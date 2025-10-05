namespace AutomationTesting.Models;

public class User
{
    public string UserName { get; set; }
    public string UserEmail { get; set; }
    public string Password { get; set; }

    // единый конструктор с опциональными параметрами
    public User(string userName = "", string userEmail = "", string password = "")
    {
        UserName = userName;
        UserEmail = userEmail;
        Password = password;
    }
    
    /*// единый конструктор с опциональными параметрами
    public User(string userEmail = "", string password = "")
    {
        UserEmail = userEmail;
        Password = password;
    }*/
}