using Order_Pricing_System.Models;

namespace Order_Pricing_System.Data;

public interface IProductRepository
{
    Product GetById(string productId);
}

