using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace OrderManagement;

public class OrderProcessor
{
    private const string OrderHistoryFileName = "order-history.txt";
    private const string HeavySeparator = "================================";
    private const string LightSeparator = "--------------------------------";
    private const decimal FailedOrderAmount = 0;

    private readonly List<string> _orderHistory = new();

    public decimal ProcessOrder(OrderRequest request)
    {
        PrintProcessingHeader();

        try
        {
            OrderValidator.Validate(request);
        }
        catch (OrderValidationException validationError)
        {
            Console.WriteLine(validationError.Message);
            return FailedOrderAmount;
        }

        return PlaceOrder(request);
    }

    public void ShowOrderHistory()
    {
        Console.WriteLine("ORDER HISTORY");

        foreach (var historyEntry in _orderHistory)
        {
            Console.WriteLine(historyEntry);
        }
    }

    private decimal PlaceOrder(OrderRequest request)
    {
        PlacedOrder order = CreatePlacedOrder(request);

        PrintPaymentSelection(order);
        PrintReceipt(order);

        if (request.ShouldUpdateInventory)
        {
            ReduceInventory(request.Items);
        }

        AddToOrderHistory(order);
        AppendToOrderHistoryFile(order);

        if (request.ShouldSendConfirmationEmail)
        {
            SendConfirmationEmail(request.Customer.Email);
        }

        PrintProcessingFooter();

        return order.FinalAmount;
    }

    private static PlacedOrder CreatePlacedOrder(OrderRequest request)
    {
        decimal subtotal = request.Items.Sum(CalculateLineTotal);
        decimal discount = DiscountCalculator.Calculate(request.DiscountCode, subtotal);

        return new PlacedOrder
        {
            OrderId = Guid.NewGuid().ToString(),
            Request = request,
            Subtotal = subtotal,
            Discount = discount,
            FinalAmount = subtotal - discount
        };
    }

    private static decimal CalculateLineTotal(OrderItem item)
    {
        return item.Price * item.Quantity;
    }

    private static void ReduceInventory(List<OrderItem> items)
    {
        foreach (var item in items)
        {
            item.AvailableStock -= item.Quantity;
        }
    }

    private void AddToOrderHistory(PlacedOrder order)
    {
        _orderHistory.Add(
            $"{order.OrderId} - {order.Request.Customer.Name} - {order.FinalAmount}");
    }

    private static void AppendToOrderHistoryFile(PlacedOrder order)
    {
        CustomerDetails customer = order.Request.Customer;

        File.AppendAllText(
            OrderHistoryFileName,
            $"{order.OrderId},{customer.Name},{customer.Email},{order.FinalAmount}"
                + Environment.NewLine);
    }

    private static void SendConfirmationEmail(string recipientEmail)
    {
        Console.WriteLine($"Sending confirmation email to {recipientEmail}");
        Console.WriteLine("Email sent successfully.");
    }

    private static void PrintProcessingHeader()
    {
        Console.WriteLine(HeavySeparator);
        Console.WriteLine(" ORDER PROCESSING");
        Console.WriteLine(HeavySeparator);
    }

    private static void PrintProcessingFooter()
    {
        Console.WriteLine("Order processed successfully.");
        Console.WriteLine(HeavySeparator);
    }

    private static void PrintPaymentSelection(PlacedOrder order)
    {
        Console.WriteLine($"{order.Request.PaymentMethod} payment selected.");
    }

    private static void PrintReceipt(PlacedOrder order)
    {
        PrintCustomerDetails(order.Request);
        PrintOrderLines(order.Request.Items);
        PrintOrderTotals(order);
    }

    private static void PrintCustomerDetails(OrderRequest request)
    {
        Console.WriteLine(LightSeparator);
        Console.WriteLine($"Customer: {request.Customer.Name}");
        Console.WriteLine($"Email: {request.Customer.Email}");
        Console.WriteLine($"Address: {request.Customer.Address}");
        Console.WriteLine($"Payment: {request.PaymentMethod}");
        Console.WriteLine(LightSeparator);
    }

    private static void PrintOrderLines(List<OrderItem> items)
    {
        foreach (var item in items)
        {
            Console.WriteLine(
                $"{item.ProductName} | {item.Quantity} | {item.Price} | {CalculateLineTotal(item)}");
        }
    }

    private static void PrintOrderTotals(PlacedOrder order)
    {
        Console.WriteLine(LightSeparator);
        Console.WriteLine($"Subtotal: {order.Subtotal}");
        Console.WriteLine($"Discount: {order.Discount}");
        Console.WriteLine($"Final Amount: {order.FinalAmount}");
        Console.WriteLine($"Order ID: {order.OrderId}");
    }
}
