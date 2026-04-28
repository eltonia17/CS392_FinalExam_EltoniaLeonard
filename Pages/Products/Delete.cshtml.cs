using CS392Midterm.Models;
using CS392Midterm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CS392Midterm.Pages.Products
{
    public class DeleteModel : PageModel
    {
        private readonly ProductService _productService;
        [BindProperty]
        public Product Product { get; set; } = new();

        public DeleteModel(ProductService productService)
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

        public IActionResult OnPost()
        {
            if (!string.IsNullOrEmpty(Product?.Id))
            {
                _productService.Delete(Product.Id!);
            }
            return RedirectToPage("Index");
        }
    }
}
