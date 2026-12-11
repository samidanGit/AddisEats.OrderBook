
using System;
using System.Collections.Generic;
using System.Linq;

namespace AddisEats.OrderBook.Models;

public class OrderBook
{
    private readonly List<Order> _orders = new();

    // Add a new order
    public void Add(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        _orders.Add(order);
    }

    // Get orders by area, sorted by total descending
    public IReadOnlyList<Order> GetOrdersByArea(string area)
    {
        return _orders
            .Where(order => order.Area == area)
            .OrderByDescending(order => order.Total)
            .ToList();
    }

    // Calculate total ETB revenue
    public decimal TotalRevenue =>
        _orders.Sum(order => order.Total);

    // Find the busiest food category
    public string? GetBusiestCategory()
    {
        return _orders
            .SelectMany(order => order.Lines)
            .GroupBy(line => line.Item.Category)
            .OrderByDescending(group =>
                group.Sum(line => line.Quantity))
            .ThenBy(group => group.Key)
            .Select(group => group.Key)
            .FirstOrDefault();
    }

    // Get five orders per page
    public IReadOnlyList<Order> GetPage(int pageNumber)
    {
        if (pageNumber <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageNumber),
                "Page number must be positive."
            );
        }

        return _orders
            .Skip((pageNumber - 1) * 5)
            .Take(5)
            .ToList();
    }
}
