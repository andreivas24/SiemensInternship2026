namespace Problem2_SieMarket.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public Customer Customer { get; set; } = null!;
    public List<OrderItem> Items { get; } = new List<OrderItem>();
    public decimal Subtotal => Items.Sum(i => i.Subtotal);

    public decimal GetFinalPrice()
    {
        decimal totalPrice = Subtotal;

        if (totalPrice > 500m)
        {
            totalPrice *= 0.90m;
        }
        return totalPrice;
    }
}
