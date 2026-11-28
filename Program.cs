using System;
using System.Collections;

public enum ProductType
{
    Food,
    Electronics
}
public record Product(string name, ProductType type, double price, int qty);


public record QtyLimitEventArgs(string name, int qty, int limit);
public class InventoryManager
{
    private List<Product> _products = new List<Product>();
    public event EventHandler<QtyLimitEventArgs>? QtyLimit;
    public void AddProduct(Product product)
    {
        _products.Add(product);
    }
    public IEnumerable<Product> GetAllProducts()
    {
        return _products;
    }
    public int CountByType(ProductType type) => _products.Where(p => p.type == type).Count();
    public void CheckQtyLimit(int limit)
    {
        foreach (var product in _products)
        {
            if (product.qty < limit)
            {
                QtyLimit?.Invoke(this, new(product.name, product.qty, limit));
            }
        }
    }
}
public class Program
{
    public static void Main()
    {
        InventoryManager inventoryManager = new InventoryManager();
        inventoryManager.AddProduct(new Product("Milk", ProductType.Food, 5.0, 8));
        inventoryManager.AddProduct(new Product("Laptop", ProductType.Electronics, 900.0, 2));
        inventoryManager.AddProduct(new Product("Mouse", ProductType.Electronics, 20.0, 40));
        Console.WriteLine(inventoryManager.CountByType(ProductType.Electronics));
        inventoryManager.QtyLimit += (sender, e) => Console.WriteLine($"LOW!!! Product {e.name} qty {e.qty} under limit {e.limit}.");
        inventoryManager.CheckQtyLimit(10);
    }
}
