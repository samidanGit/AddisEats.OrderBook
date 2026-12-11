
using AddisEats.OrderBook.Models;

MenuItem doro = new(1, "Doro Wot", "Traditional", 450.50m);
MenuItem pizza = new(2, "Pizza", "Fast Food", 550.75m);
MenuItem burger = new(3, "Burger", "Fast Food", 300m);

OrderBook book = new();

book.Add(new Order(
    new[]
    {
        new OrderLine(doro, 2),
        new OrderLine(pizza, 3)
    },
    "Samuel", "Bole"
));

book.Add(new Order(
    new[] { new OrderLine(burger, 4) },
    "Abel", "Piassa"
));

book.Add(new Order(
    new[] { new OrderLine(doro, 4) },
    "Hana", "Bole"
));

book.Add(new Order(
    new[] { new OrderLine(pizza, 2) },
    "Dawit", "Saris"
));

book.Add(new Order(
    new[] { new OrderLine(burger, 1) },
    "Meron", "Bole"
));

book.Add(new Order(
    new[] { new OrderLine(doro, 1) },
    "Yonas", "Piassa"
));

// Total revenue
Console.WriteLine("===== REVENUE =====");
Console.WriteLine($"Total Revenue: {book.TotalRevenue:F2} ETB");

// Busiest category
Console.WriteLine("\n===== BUSIEST CATEGORY =====");
Console.WriteLine($"Category: {book.GetBusiestCategory()}");

// Orders by area
Console.WriteLine("\n===== BOLE ORDERS =====");

var boleOrders = book.GetOrdersByArea("Bole");

Console.WriteLine($"Number of orders: {boleOrders.Count}");
Console.WriteLine($"Highest order: {boleOrders[0].Total:F2} ETB");

// Pagination
Console.WriteLine("\n===== PAGINATION =====");

var page1 = book.GetPage(1);
var page2 = book.GetPage(2);

Console.WriteLine($"Page 1 orders: {page1.Count}");
Console.WriteLine($"Page 2 orders: {page2.Count}");

Console.WriteLine($"First order on page 2: {page2[0].Customer}");
