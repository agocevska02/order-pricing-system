# Order Pricing System

## Run

```powershell
dotnet run --project ".\Order Pricing System\Order Pricing System.csproj"
```

API endpoint:

- `GET /api/pricing/calculate?productId=PROD-001&quantity=55&country=MK`

## Calculated Results (Required Test Cases)

Product: `PROD-001` (`Premium Widget`, unit price `12.00 EUR`)

1. quantity=55, country=MK
   - subtotal = 55 x 12.00 = 660.00
   - discount = 10% (subtotal >= 500, quantity in 50-99) => 66.00
   - subtotalAfterDiscount = 594.00
   - tax (MK 18%) = 106.92
   - finalPrice = **700.92**

2. quantity=100, country=DE
   - subtotal = 100 x 12.00 = 1200.00
   - discount = 15% (subtotal >= 500, quantity >= 100) => 180.00
   - subtotalAfterDiscount = 1020.00
   - tax (DE 20%) = 204.00
   - finalPrice = **1224.00**

3. quantity=25, country=USA
   - subtotal = 25 x 12.00 = 300.00
   - discount = 0% (subtotal < 500 threshold)
   - subtotalAfterDiscount = 300.00
   - tax (USA 10%) = 30.00
   - finalPrice = **330.00**

## Bugs Fixed

- Fixed discount threshold check to `subtotal >= 500`.
- Fixed quantity tiers to exact rules: `10-49 => 5%`, `50-99 => 10%`, `>=100 => 15%`.
- Fixed tax calculation to use **subtotal after discount** (not pre-discount subtotal).
- Added validation for invalid request data (missing product, invalid quantity, unsupported country).
- Added global exception middleware for consistent JSON error responses and logging.

## Included Files

- API startup and DI in `Order Pricing System/Program.cs`
- Endpoint in `Order Pricing System/Controllers/PricingController.cs`
- Pricing logic in `Order Pricing System/Services/PricingService.cs`
- Product repository in `Order Pricing System/Data/JsonProductRepository.cs`
- Error middleware in `Order Pricing System/Middleware/ExceptionHandlingMiddleware.cs`
- Catalog data in `Order Pricing System/products.json`

