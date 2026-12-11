
using System;
using System.Collections.Generic;
using System.Linq;

namespace AddisEats.OrderBook.Models;

public class Order
{
    public IReadOnlyList<OrderLine> Lines { get; }
    public string Customer { get; }
    public string Area { get; }

    public decimal Total => Lines.Sum(line => line.Subtotal);

    public Order(
        IEnumerable<OrderLine> lines,
        string customer,
        string area)
    {
        Lines = lines.ToList();
        Customer = customer;
        Area = area;
    }
}
