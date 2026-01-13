using WebApplication1.Models;
using Bogus;

namespace WebApplication1.Data;

public class ProductRepository : IProductRepository
{
    private readonly List<Product> _products = new();

    public ProductRepository()
    {
        var faker = new Faker<Product>()
            .RuleFor(p => p.Id, f => f.IndexFaker + 1)
            .RuleFor(p => p.Name, f => f.Commerce.Product())
            .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
            .RuleFor(p => p.Count, f => f.Random.UInt(1, 50))
            .RuleFor(p => p.Price, f => f.Random.Decimal(20, 100))
            .RuleFor(p => p.IsAvailable, true);

        _products.AddRange(faker.Generate(30));
    }

    public Product AddProduct(Product product)
    {
        _products.Add(product);
        return product;
    }

    public Task<IEnumerable<Product>> GetProductsAsync() => Task.FromResult(_products.AsEnumerable());

    public Task<Product?> GetProductByIdAsync(int id) => Task.FromResult(_products.FirstOrDefault(p => p.Id == id));
}