using Problem1_CoffeeShop.Models;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("----- Coffee Shop -----\n");

        var customer = new Customer
        {
            Id = 1,
            Name = "Andrei Vasilache",
            Membership = MembershipType.Gold
        };

        var barista = new Barista { Id = 101, Name = "Florin" };

        var order = new Order
        {
            Id = 1001,
            Customer = customer,
            PreparedBy = barista
        };

        var latte = new Beverage
        {
            Type = BeverageType.Latte,
            Size = CoffeeSize.Medium,
            BasePrice = 4.20m
        };
        latte.Extras.Add(new Extra { Name = "Vanilla syrup", Price = 0.80m });
        latte.Extras.Add(new Extra { Name = "Extra shot", Price = 0.60m });

        var cappuccino = new Beverage
        {
            Type = BeverageType.Cappuccino,
            Size = CoffeeSize.Large,
            BasePrice = 5.10m
        };

        order.Items.Add(new OrderItem { Beverage = latte, PriceAtOrderTime = latte.CalculatePrice() });
        order.Items.Add(new OrderItem { Beverage = cappuccino, PriceAtOrderTime = cappuccino.CalculatePrice() });

        order.FinalizeOrder();

        Console.WriteLine($"Order #{order.Id} prepared by {barista.Name}");
        Console.WriteLine($"Customer: {customer.Name} ({customer.Membership})");
        Console.WriteLine($"Date: {order.CreatedAt:yyyy-MM-dd HH:mm}");
        Console.WriteLine("\nItems:");

        foreach (var item in order.Items)
        {
            var b = item.Beverage;
            Console.WriteLine($" - {b.Size} {b.Type} {item.PriceAtOrderTime:F2}€");
            foreach (var ex in b.Extras)
            {
                Console.WriteLine($" + {ex.Name} {ex.Price:F2}€");
            }
        }

        Console.WriteLine($"\nTotal: {order.TotalPrice:F2}€");
        Console.WriteLine($"Points earned: {(int)Math.Floor(order.TotalPrice) * (customer.Membership == MembershipType.Gold ? 2 : 1)}");
        Console.WriteLine($"New balance: {customer.PointsBalance} points");
    }
}