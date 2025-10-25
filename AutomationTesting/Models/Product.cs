namespace AutomationTesting.Models;

public class Product
{
    public string ProductName { get; set; }
    public string ProductPrice { get; set; }

    public Product(string name, string price)
    {
        ProductName = name;
        ProductPrice = price;
    }
}