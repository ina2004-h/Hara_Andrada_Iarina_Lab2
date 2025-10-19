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
    public class IndexModel : PageModel
    {
        private readonly Hara_Andrada_Iarina_Lab2.Data.Hara_Andrada_Iarina_Lab2Context _context;

        public IndexModel(Hara_Andrada_Iarina_Lab2.Data.Hara_Andrada_Iarina_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .ToListAsync();
        }
    }
}
