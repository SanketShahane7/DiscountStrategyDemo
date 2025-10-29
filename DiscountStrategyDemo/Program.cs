using DiscountStrategyDemo;

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Application Started..!!");

decimal cartTotal = 500;

Console.WriteLine("\nApplying Seasonal Discount:");
var seasonalCheckout = new CheckoutService(SeasonalDiscount.ApplySeasonalDiscount);
seasonalCheckout.FinalizeOrder(cartTotal);

Console.WriteLine("\nApplying Loyalty Discount:");
var loyaltyCheckout = new CheckoutService(LoyaltyDiscount.ApplyLoyaltyDiscount);
loyaltyCheckout.FinalizeOrder(cartTotal);


Console.WriteLine("\nApplication Ended..!!");