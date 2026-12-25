namespace OrderManagement;

public static class PaymentMethods
{
    public const string Cash = "Cash";
    public const string Card = "Card";
    public const string Upi = "UPI";

    public static bool IsSupported(string paymentMethod)
    {
        return paymentMethod == Cash
            || paymentMethod == Card
            || paymentMethod == Upi;
    }
}
