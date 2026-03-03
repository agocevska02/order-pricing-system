using Order_Pricing_System.Data;
using Order_Pricing_System.Exceptions;
using Order_Pricing_System.Models;

namespace Order_Pricing_System.Services;

public class PricingService : IPricingService
{
    private readonly IProductRepository _productRepository;
    private readonly ILogger<PricingService> _logger;

    public PricingService(IProductRepository productRepository, ILogger<PricingService> logger)
    {
        _productRepository = productRepository;
        _logger = logger;
    }

    public PricingResponse CalculatePrice(OrderRequest request)
    {
        ValidateRequest(request);

        var normalizedCountry = request.Country.Trim().ToUpperInvariant();
        var product = _productRepository.GetById(request.ProductId.Trim());

        var subtotal = request.Quantity * product.Price;

        var discountPct = CalculateDiscount(request.Quantity, subtotal);
        var discountAmount = subtotal * discountPct;
        var subtotalAfterDiscount = subtotal - discountAmount;

        var taxRate = GetTaxRate(normalizedCountry);
        var taxAmount = subtotalAfterDiscount * taxRate;

        var finalPrice = subtotalAfterDiscount + taxAmount;

        _logger.LogInformation(
            "Calculated price for ProductId={ProductId}, Quantity={Quantity}, Country={Country}, FinalPrice={FinalPrice}",
            request.ProductId,
            request.Quantity,
            normalizedCountry,
            finalPrice);

        return BuildResponse(product, request, normalizedCountry, subtotal, discountPct, discountAmount, subtotalAfterDiscount, taxRate, taxAmount, finalPrice);
    }

    private static decimal CalculateDiscount(int quantity, decimal subtotal)
    {
        if (subtotal < 500m)
        {
            return 0m;
        }

        if (quantity >= 100)
        {
            return 0.15m;
        }

        if (quantity >= 50)
        {
            return 0.10m;
        }

        if (quantity >= 10)
        {
            return 0.05m;
        }

        return 0m;
    }

    private static decimal GetTaxRate(string country)
    {
        return country switch
        {
            "MK" => 0.18m,
            "DE" => 0.20m,
            "FR" => 0.20m,
            "USA" => 0.10m,
            _ => throw new ValidationException($"Unsupported country '{country}'. Allowed values: MK, DE, FR, USA.")
        };
    }

    private static PricingResponse BuildResponse(
        Product product,
        OrderRequest request,
        string normalizedCountry,
        decimal subtotal,
        decimal discountPct,
        decimal discountAmount,
        decimal subtotalAfterDiscount,
        decimal taxRate,
        decimal taxAmount,
        decimal finalPrice)
    {
        return new PricingResponse
        {
            ProductId = product.Id,
            ProductName = product.Name,
            Quantity = request.Quantity,
            UnitPrice = product.Price,
            Country = normalizedCountry,
            Subtotal = subtotal,
            Discount = new DiscountDetails
            {
                Percentage = discountPct,
                Amount = discountAmount
            },
            SubtotalAfterDiscount = subtotalAfterDiscount,
            Tax = new TaxDetails
            {
                Country = normalizedCountry,
                Rate = taxRate,
                Amount = taxAmount
            },
            FinalPrice = finalPrice
        };
    }

    private static void ValidateRequest(OrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ProductId))
        {
            throw new ValidationException("ProductId is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Country))
        {
            throw new ValidationException("Country is required.");
        }

        if (request.Quantity <= 0)
        {
            throw new ValidationException("Quantity must be greater than zero.");
        }
    }
}

