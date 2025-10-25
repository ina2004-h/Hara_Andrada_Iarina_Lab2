using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Hara_Andrada_Iarina_Lab2.Data;
using Hara_Andrada_Iarina_Lab2.Models;

namespace Hara_Andrada_Iarina_Lab2.Pages.Books
{
    public class DetailsModel : PageModel
    {
        private readonly Hara_Andrada_Iarina_Lab2.Data.Hara_Andrada_Iarina_Lab2Context _context;

        public DetailsModel(Hara_Andrada_Iarina_Lab2.Data.Hara_Andrada_Iarina_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Book = await _context.Book
            .Include(b => b.Author)
            .Include(b => b.Publisher)
            .Include(b => b.BookCategories)
                .ThenInclude(b => b.Category)
             .AsTracking()
            .FirstOrDefaultAsync(m => m.ID == id);
            if (Book == null)
            {
                return NotFound();
            }
            return Page();
        }
    }
}
