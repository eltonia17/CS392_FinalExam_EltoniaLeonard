using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CS392Midterm.Data;
using CS392Midterm.Models;

namespace CS392Final.Pages.Test_esl
{
    [Authorize(Roles = "Admin")]
    public class EditModel : PageModel
    {
        private readonly CS392Midterm.Data.ApplicationDbContext _context;

        public EditModel(CS392Midterm.Data.ApplicationDbContext context)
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

            var test_esl =  await _context.Test_esl.FirstOrDefaultAsync(m => m.Id == id);
            if (test_esl == null)
            {
                return NotFound();
            }
            Test_esl = test_esl;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Test_esl).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Test_eslExists(Test_esl.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool Test_eslExists(int id)
        {
            return _context.Test_esl.Any(e => e.Id == id);
        }
    }
}
