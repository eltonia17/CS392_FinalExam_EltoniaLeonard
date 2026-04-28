using CS392Midterm.Models;
using CS392Midterm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CS392Midterm.Pages.Products
{
    public class DetailsModel : PageModel
    {
        private readonly ProductService _productService;
        public Product Product { get; set; } = new();

        public DetailsModel(ProductService productService)
        {
            _productService = productService;
        }

        public IActionResult OnGet(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }
            var product = _productService.GetById(id);
            if (product is null)
            {
                return NotFound();
            }
            Product = product!;
            return Page();
        }
    }
}
