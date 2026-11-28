using System;
using System.Collections;
public record Product(string name, string type, double price, int qty);

public class InventoryManager
{
    public ArrayList items = new ArrayList();
    public void AddItem(object x)
    {
        items.Add(x);
    }
    public ArrayList GetItems()
    {
        return items;
    }
    public int filterByType(string t)
    {
        int c = 0;
        foreach (var i in items)
        {
            Product pr = (Product)i;
            if (pr.type == t)
            {
                c++;
            }
        }
        return c;
    }
    public void CheckQty()
    {
        foreach (var i in items)
        {
            Product p = (Product)i;
            if (p.qty < 10)
            {
                Console.WriteLine("LOW!!!: " + p.name + " q=" + p.qty);
            }
        }
    }
}
public class Program
{
    public static void Main()
    {
        InventoryManager inv = new InventoryManager();
        inv.AddItem(new Product("Milk", "Food", 5.0, 8));
        inv.AddItem(new Product("Laptop", "Elec", 900.0, 2));
        inv.AddItem(new Product("Mouse", "Elec", 20.0, 40));
        Console.WriteLine(inv.filterByType("Elec"));
        inv.CheckQty();
    }
}
