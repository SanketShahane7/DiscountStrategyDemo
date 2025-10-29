namespace DiscountStrategyDemo
{
    public static class LoyaltyDiscount
    {
        public static decimal ApplyLoyaltyDiscount(decimal amount)
        {
            return amount - 50; // Flat ₹50 off
        }
    }
}