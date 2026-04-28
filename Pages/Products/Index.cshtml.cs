using CS392Midterm.Models;
using CS392Midterm.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace CS392Midterm.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly ProductService _productService;
        public List<Product> Products { get; set; } = new();

        public IndexModel(ProductService productService)
        {
            _productService = productService;
        }

        public void OnGet()
        {
            Products = _productService.GetAll();
        }
    }
}
