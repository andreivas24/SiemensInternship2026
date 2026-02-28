namespace Problem1_CoffeeShop.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public Customer? Customer { get; set; }
    public Barista PreparedBy { get; set; } = null!;
    public List<OrderItem> Items { get; } = new();

    public decimal TotalPrice { get; private set; }

    public void CalculateTotal()
    {
        TotalPrice = Items.Sum(item => item.PriceAtOrderTime);
    }

    public void FinalizeOrder()
    {
        CalculateTotal();
        if (Customer != null)
        {
            Customer.AddPoints(TotalPrice);
        }
    }
}
