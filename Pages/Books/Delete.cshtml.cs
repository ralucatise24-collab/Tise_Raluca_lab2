using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tise_Raluca_lab2.Data;
using Tise_Raluca_lab2.Models;

namespace Tise_Raluca_lab2.Pages.Books
{
    public class DeleteModel : PageModel
    {
        private readonly Tise_Raluca_lab2.Data.Tise_Raluca_lab2Context _context;

        public DeleteModel(Tise_Raluca_lab2.Data.Tise_Raluca_lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book = await _context.Book
                .Include(b => b.Author)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
