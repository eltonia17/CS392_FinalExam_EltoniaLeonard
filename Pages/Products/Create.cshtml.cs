using CS392Midterm.Models;
using CS392Midterm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CS392Midterm.Pages.Products
{
    public class CreateModel : PageModel
    {
        private readonly ProductService _productService;

        [BindProperty]
        public Product Product { get; set; } = new();

        [BindProperty]
        public string TagsInput { get; set; } = "";

        public CreateModel(ProductService productService)
        {
            _productService = productService;
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            // Split tags input into list
            if (!string.IsNullOrWhiteSpace(TagsInput))
                Product.Tags = TagsInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            else
                Product.Tags = new List<string>();
            _productService.Create(Product);
            return RedirectToPage("Index");
        }
    }
}
