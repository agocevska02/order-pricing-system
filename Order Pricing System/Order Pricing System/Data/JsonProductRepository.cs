using System.Text.Json;
using Order_Pricing_System.Exceptions;
using Order_Pricing_System.Models;

namespace Order_Pricing_System.Data;

public class JsonProductRepository : IProductRepository
{
    private readonly Dictionary<string, Product> _products;

    public JsonProductRepository(IWebHostEnvironment environment, ILogger<JsonProductRepository> logger)
    {
        var filePath = Path.Combine(environment.ContentRootPath, "products.json");

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"products.json was not found at '{filePath}'.");
        }

        var fileContent = File.ReadAllText(filePath);
        var catalog = JsonSerializer.Deserialize<ProductCatalog>(fileContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (catalog?.Products is null || catalog.Products.Count == 0)
        {
            throw new InvalidOperationException("products.json is empty or invalid.");
        }

        _products = catalog.Products.ToDictionary(p => p.Id, p => p, StringComparer.OrdinalIgnoreCase);
        logger.LogInformation("Loaded {ProductCount} products from products.json", _products.Count);
    }

    public Product GetById(string productId)
    {
        if (_products.TryGetValue(productId, out var product))
        {
            return product;
        }

        throw new NotFoundException($"Product '{productId}' was not found.");
    }

    private sealed class ProductCatalog
    {
        public List<Product> Products { get; set; } = [];
    }
}

