using System.Collections.Generic;

namespace OrderManagement;

public class OrderRequest
{
    public List<OrderItem> Items { get; init; }
    public CustomerDetails Customer { get; init; }
    public string PaymentMethod { get; init; }
    public string DiscountCode { get; init; }
    public bool ShouldSendConfirmationEmail { get; init; }
    public bool ShouldUpdateInventory { get; init; }
}
