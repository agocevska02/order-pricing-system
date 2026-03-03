using Order_Pricing_System.Models;

namespace Order_Pricing_System.Services;

public interface IPricingService
{
    PricingResponse CalculatePrice(OrderRequest request);
}

