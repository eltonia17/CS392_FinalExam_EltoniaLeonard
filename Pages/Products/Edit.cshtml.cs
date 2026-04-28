using CS392Midterm.Models;
using CS392Midterm.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CS392Midterm.Pages.Products
{
    public class EditModel : PageModel
    {
        private readonly ProductService _productService;

        [BindProperty]
        public Product Product { get; set; } = new();

        [BindProperty]
        public string TagsInput { get; set; } = "";

        public EditModel(ProductService productService)
        {
            _productService = productService;
        }

        public IActionResult OnGet(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }
            Product = _productService.GetById(id);
            if (Product is null)
            {
                return NotFound();
            }
            // Join tags for display
            TagsInput = Product.Tags != null ? string.Join(", ", Product.Tags) : "";
            return Page();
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
            _productService.Update(Product.Id, Product);
            return RedirectToPage("Index");
        }
    }
}
