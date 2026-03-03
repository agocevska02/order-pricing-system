using Microsoft.AspNetCore.Mvc;
using Order_Pricing_System.Models;
using Order_Pricing_System.Services;

namespace Order_Pricing_System.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PricingController : ControllerBase
{
    private readonly IPricingService _pricingService;

    public PricingController(IPricingService pricingService)
    {
        _pricingService = pricingService;
    }

    [HttpGet("calculate")]
    public ActionResult<PricingResponse> Calculate([FromQuery] string productId, [FromQuery] int quantity, [FromQuery] string country)
    {
        var request = new OrderRequest
        {
            ProductId = productId,
            Quantity = quantity,
            Country = country
        };

        var response = _pricingService.CalculatePrice(request);
        return Ok(response);
    }
}

