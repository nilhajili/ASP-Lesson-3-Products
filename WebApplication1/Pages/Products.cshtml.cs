using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class ProductsModel : PageModel
    {
        private readonly ProductService _service;

        public IEnumerable<Product> Products { get; set; } = Enumerable.Empty<Product>();

        public ProductsModel(ProductService service)
        {
            _service = service;
        }

        public async Task OnGetAsync()
        {
            Products = await _service.GetProductsAsync();
        }
    }
}