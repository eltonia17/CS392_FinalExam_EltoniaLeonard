using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CS392Midterm.Data;
using CS392Midterm.Models;

namespace CS392Final.Pages.Test_esl
{
    [Authorize(Roles = "Admin")]
    public class DeleteModel : PageModel
    {
        private readonly CS392Midterm.Data.ApplicationDbContext _context;

        public DeleteModel(CS392Midterm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public CS392Midterm.Models.Test_esl Test_esl { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var test_esl = await _context.Test_esl.FirstOrDefaultAsync(m => m.Id == id);

            if (test_esl is not null)
            {
                Test_esl = test_esl;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var test_esl = await _context.Test_esl.FindAsync(id);
            if (test_esl != null)
            {
                Test_esl = test_esl;
                _context.Test_esl.Remove(Test_esl);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
