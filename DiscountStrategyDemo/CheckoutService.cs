using System;

namespace DiscountStrategyDemo
{
    public class CheckoutService
    {
        private readonly DiscountStrategy _discountStrategy;

        public CheckoutService(DiscountStrategy discountStrategy)
        {
            _discountStrategy = discountStrategy;
        }

        public decimal FinalizeOrder(decimal cartTotal)
        {
            decimal discountedTotal = _discountStrategy(cartTotal);
            Console.WriteLine($"Original: ₹{cartTotal}, Discounted: ₹{discountedTotal}");
            return discountedTotal;
        }
    }
}