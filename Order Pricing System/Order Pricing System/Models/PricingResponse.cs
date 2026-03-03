namespace Order_Pricing_System.Models;

public class PricingResponse
{
    public string ProductId { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string Country { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public DiscountDetails Discount { get; set; } = new();
    public decimal SubtotalAfterDiscount { get; set; }
    public TaxDetails Tax { get; set; } = new();
    public decimal FinalPrice { get; set; }
}

public class DiscountDetails
{
    public decimal Percentage { get; set; }
    public decimal Amount { get; set; }
}

public class TaxDetails
{
    public string Country { get; set; } = string.Empty;
    public decimal Rate { get; set; }
    public decimal Amount { get; set; }
}

