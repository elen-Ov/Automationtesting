namespace AutomationTesting.Utils;

public class StringUtils
{
    public static string GenerateRandomString(int length)
    {
        var random = new Random();
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        return new string(
            Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
    }
    
    // генерация строки для создания имени пользователя и email
    // кортеж (tuple) позволяют методу возвращать несколько значений без создания отдельного класса или структуры
    public static (string Email, string UserName) GenerateEmailAndUserName(int length)
    {
        string random = GenerateRandomString(length);
        return (random + "@gmail.com", random); // возвращаем кортеж
    }
    
    public static string GenerateRandomStringWithNumbers(int length)
    {
        var random = new Random();
        const string chars = "0123456789";
        return new string(
            Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
    }
}