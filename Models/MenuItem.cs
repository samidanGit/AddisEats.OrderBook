
namespace AddisEats.OrderBook.Models;

public record MenuItem
{
    public int Id { get; }
    public string Name { get; }
    public string Category { get; }
    public decimal Price { get; }

    public MenuItem(int id, string name, string category, decimal price)
    {
        if (price <= 0)
        {
            throw new ArgumentException("Price must be positive.");
        }

        Id = id;
        Name = name;
        Category = category;
        Price = price;
    }
}
