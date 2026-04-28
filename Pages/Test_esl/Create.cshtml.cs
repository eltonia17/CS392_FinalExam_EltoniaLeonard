using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using CS392Midterm.Data;
using CS392Midterm.Models;

namespace CS392Final.Pages.Test_esl
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly CS392Midterm.Data.ApplicationDbContext _context;

        public CreateModel(CS392Midterm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public CS392Midterm.Models.Test_esl Test_esl { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Test_esl.Add(Test_esl);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
