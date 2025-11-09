using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Hara_Andrada_Iarina_Lab2.Models;

namespace Hara_Andrada_Iarina_Lab2.Data
{
    public class Hara_Andrada_Iarina_Lab2Context : DbContext
    {
        public Hara_Andrada_Iarina_Lab2Context (DbContextOptions<Hara_Andrada_Iarina_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Hara_Andrada_Iarina_Lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Hara_Andrada_Iarina_Lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Hara_Andrada_Iarina_Lab2.Models.Author> Author { get; set; } = default!;
        public DbSet<Hara_Andrada_Iarina_Lab2.Models.Category> Category { get; set; } = default!;
        public DbSet<Hara_Andrada_Iarina_Lab2.Models.Member> Member { get; set; } = default!;
        public DbSet<Hara_Andrada_Iarina_Lab2.Models.Borrowing> Borrowing { get; set; } = default!;
    }
}
