namespace OrderManagement;

public class PlacedOrder
{
    public string OrderId { get; init; }
    public OrderRequest Request { get; init; }
    public decimal Subtotal { get; init; }
    public decimal Discount { get; init; }
    public decimal FinalAmount { get; init; }
}
