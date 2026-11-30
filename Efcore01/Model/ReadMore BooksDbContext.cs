using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Efcore01.Model
{
    internal class ReadMore_BooksDbContext : DbContext
    {
      //  public ReadMore_BooksDbContext(DbContextOptions<ReadMore_BooksDbContext> options) : base(options)
      //  {
      //  }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=ReadMore_Books;Trusted_Connection=True;");
        }

        public DbSet<Authors> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Categories> Categories { get; set; }
    }
}
