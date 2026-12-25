using System;
using System.Collections.Generic;

namespace OrderManagement;

internal class Program
{
    private static void Main(string[] args)
    {
        var orderProcessor = new OrderProcessor();

        decimal totalAmount = orderProcessor.ProcessOrder(CreateSampleOrderRequest());

        Console.WriteLine($"Returned Total: {totalAmount}");

        orderProcessor.ShowOrderHistory();

        Console.ReadLine();
    }

    private static OrderRequest CreateSampleOrderRequest()
    {
        return new OrderRequest
        {
            Items = CreateSampleItems(),
            Customer = new CustomerDetails
            {
                Name = "Rahul",
                Email = "rahul@example.com",
                Address = "Patna, Bihar"
            },
            PaymentMethod = PaymentMethods.Upi,
            DiscountCode = "SAVE10",
            ShouldSendConfirmationEmail = true,
            ShouldUpdateInventory = true
        };
    }

    private static List<OrderItem> CreateSampleItems()
    {
        return new List<OrderItem>
        {
            new OrderItem
            {
                ProductName = "Laptop",
                Price = 50000,
                Quantity = 1,
                AvailableStock = 5
            },
            new OrderItem
            {
                ProductName = "Mouse",
                Price = 1000,
                Quantity = 2,
                AvailableStock = 10
            }
        };
    }
}
