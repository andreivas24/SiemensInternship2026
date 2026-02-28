namespace Problem1_CoffeeShop.Models;

public class Beverage
{
    public BeverageType Type { get; set; }
    public CoffeeSize Size { get; set; }
    public List<Extra> Extras { get; } = new();

    public decimal BasePrice { get; set; }

    public decimal CalculatePrice()
    {
        decimal total = BasePrice;

        foreach (var extra in Extras)
        {
            total += extra.Price;
        }
        return total;
    }
}
