namespace DiscountStrategyDemo
{
    public static class SeasonalDiscount
    {
        public static decimal ApplySeasonalDiscount(decimal amount)
        {
            return amount * 0.9m; // 10% off
        }
    }
}