using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Efcore01.Model
{
    internal class Book
    {
        [Key]
        public int BookId { get; set; }
        public int ISBNNumber { get; set; }
        public string? Title { get; set; }
        public int Price { get; set; }
        public int NumberOfPages { get; set; }
        public string? PublicationYear { get; set; }
        public int stock { get; set; }

    }
}
