using AutomationTesting.Models;

namespace AutomationTesting.Builders;

// реализация паттерна проектирования Builder
// используется для пошагового создания сложных объектов, особенно когда объект имеет много полей (обязательных и опциональных)
// Как работает паттерн Builder в этом классе
// Инициализация: Создаётся экземпляр UserBuilder (например, new UserBuilder()). Поля userName и userPassword пустые.
// Настройка: Вызываются методы WithName и/или WithPassword для установки значений. Каждый метод возвращает билдер, позволяя fluent interface (цепочки вызовов).
// Сборка: Метод Build() создаёт и возвращает объект User на основе накопленных данных.
// Неизменность: Каждый вызов Build() создаёт новый объект User, не изменяя билдер (можно переиспользовать билдер для создания нескольких пользователей).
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