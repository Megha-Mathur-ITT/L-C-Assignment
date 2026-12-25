namespace OrderManagement;

public static class DiscountCalculator
{
    private const string Save10Code = "SAVE10";
    private const string Save20Code = "SAVE20";
    private const string WelcomeCode = "WELCOME";

    private const decimal Save10Rate = 0.10m;
    private const decimal Save20Rate = 0.20m;
    private const decimal WelcomeRate = 0.05m;

    public static decimal Calculate(string discountCode, decimal subtotal)
    {
        return discountCode switch
        {
            Save10Code => subtotal * Save10Rate,
            Save20Code => subtotal * Save20Rate,
            WelcomeCode => subtotal * WelcomeRate,
            _ => 0m
        };
    }
}
