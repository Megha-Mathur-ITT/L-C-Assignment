using System.Collections.Generic;

namespace OrderManagement;

public static class OrderValidator
{
    public static void Validate(OrderRequest request)
    {
        EnsureOrderHasItems(request.Items);
        EnsureCustomerDetailsArePresent(request.Customer);
        EnsurePaymentMethodIsSupported(request.PaymentMethod);
        EnsureEveryItemIsOrderable(request.Items);
    }

    private static void EnsureOrderHasItems(List<OrderItem> items)
    {
        if (items == null || items.Count == 0)
        {
            throw new OrderValidationException("Order items cannot be empty.");
        }
    }

    private static void EnsureCustomerDetailsArePresent(CustomerDetails customer)
    {
        EnsureNotEmpty(customer.Name, "Customer name is required.");
        EnsureNotEmpty(customer.Email, "Email is required.");
        EnsureNotEmpty(customer.Address, "Address is required.");
    }

    private static void EnsureNotEmpty(string value, string errorMessage)
    {
        if (string.IsNullOrEmpty(value))
        {
            throw new OrderValidationException(errorMessage);
        }
    }

    private static void EnsurePaymentMethodIsSupported(string paymentMethod)
    {
        if (!PaymentMethods.IsSupported(paymentMethod))
        {
            throw new OrderValidationException("Invalid payment method.");
        }
    }

    private static void EnsureEveryItemIsOrderable(List<OrderItem> items)
    {
        foreach (var item in items)
        {
            EnsureItemIsOrderable(item);
        }
    }

    private static void EnsureItemIsOrderable(OrderItem item)
    {
        if (!HasValidPriceAndQuantity(item))
        {
            throw new OrderValidationException("Invalid product details.");
        }

        if (!HasSufficientStock(item))
        {
            throw new OrderValidationException(
                $"Insufficient stock for {item.ProductName}");
        }
    }

    private static bool HasValidPriceAndQuantity(OrderItem item)
    {
        return item.Price > 0 && item.Quantity > 0;
    }

    private static bool HasSufficientStock(OrderItem item)
    {
        return item.Quantity <= item.AvailableStock;
    }
}
