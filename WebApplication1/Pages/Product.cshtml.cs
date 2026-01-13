using WebApplication1.Models;
using WebApplication1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class ProductModel : PageModel
    {
        private readonly ProductService _service;

        public Product? Product { get; set; }

        public ProductModel(ProductService service)
        {
            _service = service;
        }

        // Route optional int? id
        public async Task OnGetAsync(int? id)
        {
            if (id == null)
            {
                Product = null;
                return;
            }

            Product = await _service.GetProductByIdAsync(id.Value);
        }
    }
}