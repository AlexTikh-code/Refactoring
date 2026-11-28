using System;
using System.Collections;

public enum ProductType
{
    Food,
    Electronics
}
public record Product(string name, ProductType type, double price, int qty);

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
    public int CountByType(ProductType type) => _products.Where(p => p.type == type).Count();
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
        inv.AddProduct(new Product("Milk", ProductType.Food, 5.0, 8));
        inv.AddProduct(new Product("Laptop", ProductType.Electronics, 900.0, 2));
        inv.AddProduct(new Product("Mouse", ProductType.Electronics, 20.0, 40));
        Console.WriteLine(inv.CountByType(ProductType.Electronics));
        inv.CheckQty();
    }
}
