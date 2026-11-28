using System;
using System.Collections;
public record Product(string name, string type, double price, int qty);

public class InventoryManager
{
    private List<Product> _products = new List<Product>();
    public void AddProduct(Product product)
    {
        _products.Add(product);
    }
    public IEnumerable<Product> GetAllProducts()
    {
        return _products;
    }
    public int CountByType(string t) => _products.Where(p => p.type == t).Count();
    public void CheckQty()
    {
        foreach (var product in _products)
        {
            if (product.qty < 10)
            {
                Console.WriteLine("LOW!!!: " + product.name + " q=" + product.qty);
            }
        }
    }
}
public class Program
{
    public static void Main()
    {
        InventoryManager inv = new InventoryManager();
        inv.AddProduct(new Product("Milk", "Food", 5.0, 8));
        inv.AddProduct(new Product("Laptop", "Elec", 900.0, 2));
        inv.AddProduct(new Product("Mouse", "Elec", 20.0, 40));
        Console.WriteLine(inv.CountByType("Elec"));
        inv.CheckQty();
    }
}
