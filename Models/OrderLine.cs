
namespace AddisEats.OrderBook.Models;

public record OrderLine
{
    public MenuItem Item { get; }
    public int Quantity { get; }

    public decimal Subtotal => Item.Price * Quantity;

    public OrderLine(MenuItem item, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be positive.");
        }

        Item = item;
        Quantity = quantity;
    }
}
