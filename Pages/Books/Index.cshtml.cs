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
    public class IndexModel : PageModel
    {
        private readonly Tise_Raluca_lab2.Data.Tise_Raluca_lab2Context _context;

        public IndexModel(Tise_Raluca_lab2.Data.Tise_Raluca_lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Books { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Books = await _context.Book
                   .Include(b => b.Author)
                   .Include(b => b.Publisher)
                   .ToListAsync();
        }
    }
}
