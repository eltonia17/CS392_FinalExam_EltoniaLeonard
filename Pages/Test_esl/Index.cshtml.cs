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
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly CS392Midterm.Data.ApplicationDbContext _context;

        public IndexModel(CS392Midterm.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<CS392Midterm.Models.Test_esl> Test_esl { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Test_esl = await _context.Test_esl.ToListAsync();
        }
    }
}
