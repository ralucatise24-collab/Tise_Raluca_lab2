using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tise_Raluca_lab2.Models;

namespace Tise_Raluca_lab2.Data
{
    public class Tise_Raluca_lab2Context : DbContext
    {
        public Tise_Raluca_lab2Context (DbContextOptions<Tise_Raluca_lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Tise_Raluca_lab2.Models.Book> Book { get; set; } = default!;
        public DbSet<Tise_Raluca_lab2.Models.Publisher> Publisher { get; set; } = default!;
        public DbSet<Tise_Raluca_lab2.Models.Author> Author { get; set; } = default!;
    }
}
