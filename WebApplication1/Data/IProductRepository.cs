using WebApplication1.Models;

namespace WebApplication1.Data;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Product AddProduct(Product product);
}