namespace Problem1_CoffeeShop.Models;

public class OrderItem
{
    public Beverage Beverage { get; set; } = null!;
    public decimal PriceAtOrderTime { get; set; }
}
