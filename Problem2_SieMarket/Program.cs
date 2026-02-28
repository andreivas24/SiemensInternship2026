using Problem2_SieMarket.Models;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Andrei Vasilache" },
            new Customer { Id = 2, Name = "Florin Vasilache" }
        };

        var order1 = new Order { Id = 101, Customer = customers[0] };
        order1.Items.AddRange(new[]
        {
            new OrderItem { ProductName = "Laptop", Quantity = 1, UnitPrice = 1200m },
            new OrderItem { ProductName = "Mouse",  Quantity = 2, UnitPrice = 25m   }
        });
        customers[0].Orders.Add(order1);

        var order2 = new Order { Id = 102, Customer = customers[0] };
        order2.Items.Add(new OrderItem { ProductName = "Monitor", Quantity = 1, UnitPrice = 320m });
        customers[0].Orders.Add(order2);

        var order3 = new Order { Id = 103, Customer = customers[1] };
        order3.Items.AddRange(new[]
        {
            new OrderItem { ProductName = "Phone", Quantity = 1, UnitPrice = 899m },
            new OrderItem { ProductName = "Case",  Quantity = 1, UnitPrice = 35m  }
        });
        customers[1].Orders.Add(order3);

        Console.WriteLine("----- Orders & Discounts -----");
        foreach (var order in new[] { order1, order2, order3 })
        {
            Console.WriteLine($"Order {order.Id} by {order.Customer.Name}");
            Console.WriteLine($"Subtotal: {order.Subtotal}€");
            Console.WriteLine($"Final: {order.GetFinalPrice()}€");
            Console.WriteLine();
        }

        var topSpender = customers
            .OrderByDescending(c => c.Orders.Sum(o => o.GetFinalPrice()))
            .FirstOrDefault();

        Console.WriteLine($"Customer who spent most: {topSpender?.Name}");
        Console.WriteLine($"Total spent: {topSpender?.Orders.Sum(o => o.GetFinalPrice()):F2}€");

        Console.WriteLine("\n----- Popular Products -----");
        var allItems = customers.SelectMany(c => c.Orders).SelectMany(o => o.Items);
        var popular = allItems
            .GroupBy(i => i.ProductName)
            .Select(g => new { Product = g.Key, TotalQty = g.Sum(i => i.Quantity) })
            .OrderByDescending(x => x.TotalQty);

        foreach (var p in popular)
        {
            Console.WriteLine($"{p.Product} : {p.TotalQty} units");
        }
    }
}