namespace Problem1_CoffeeShop.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public MembershipType Membership { get; set; } = MembershipType.Regular;

    public int PointsBalance { get; set; }

    public void AddPoints(decimal amountSpent)
    {
        int points = Membership switch
        {
            MembershipType.Regular => (int)Math.Floor(amountSpent),
            MembershipType.Gold => (int)Math.Floor(amountSpent) * 2,
            _ => 0
        };
        PointsBalance += points;
    }

    public bool TryRedeemPoints(int pointsNeeded)
    {
        if (PointsBalance >= pointsNeeded)
        {
            PointsBalance -= pointsNeeded;
            return true;
        }
        return false;
    }
}
