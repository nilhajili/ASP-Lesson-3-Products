using WebApplication1.Models;
using WebApplication1.Data;

namespace WebApplication1.Services;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Product>> GetProductsAsync() => _repository.GetProductsAsync();

    public Task<Product?> GetProductByIdAsync(int id) => _repository.GetProductByIdAsync(id);

    public Product AddProduct(Product product)
    {
        if (product.Count > 0) product.IsAvailable = true;
        _repository.AddProduct(product);
        return product;
    }
}