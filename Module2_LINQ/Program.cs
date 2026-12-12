namespace Module2_LINQ;

public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal TotalAmount { get; set; }
    public bool IsDelivered { get; set; }
}

internal class Program
{
    private static void Main()
    {
        List<Order> orders =
        [
            new() { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
            new() { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
            new() { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
            new() { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
            new() { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
            new() { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
        ];

        var deliveredOrders = orders
            .Where(order => order.IsDelivered)
            .Select(order => new { order.OrderId, order.CustomerName, order.TotalAmount });

        Console.WriteLine("1. Delivered Orders");
        deliveredOrders.ToList().ForEach(order =>
            Console.WriteLine($"{order.OrderId} | {order.CustomerName} | {order.TotalAmount:C}"));

        var highValueElectronics = orders
            .Where(order => order.Category == "Electronics" && order.TotalAmount > 500m)
            .Select(order => new { order.OrderId, order.CustomerName, order.TotalAmount });

        Console.WriteLine("\n2. Electronics orders above 500");
        highValueElectronics.ToList().ForEach(order =>
            Console.WriteLine($"{order.OrderId} | {order.CustomerName} | {order.TotalAmount:C}"));

        Console.WriteLine($"\n3. Total sales: {orders.Sum(order => order.TotalAmount):C}");

        var categorySummary = orders
            .GroupBy(order => order.Category)
            .Select(group => new
            {
                Category = group.Key,
                OrderCount = group.Count(),
                TotalSales = group.Sum(order => order.TotalAmount)
            });

        Console.WriteLine("\n4. Category-wise summary");
        categorySummary.ToList().ForEach(item =>
            Console.WriteLine($"{item.Category} | Orders: {item.OrderCount} | Sales: {item.TotalSales:C}"));

        var highestOrder = orders.OrderByDescending(order => order.TotalAmount).FirstOrDefault();
        Console.WriteLine("\n5. Highest-value order");
        Console.WriteLine(highestOrder is null
            ? "No orders available."
            : $"{highestOrder.OrderId} | {highestOrder.CustomerName} | {highestOrder.TotalAmount:C}");
    }
}
