using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Efcore01.Model
{
    internal class Categories
    {
        [Key]
        public int CategoryId { get; set; }
        [MaxLength(30)]
        public string? CategoryName { get; set; }
        [Required, MaxLength(200)]
        public string Description { get; set; }
        [Required]  
        public bool IsActive { get; set; }
    }
}
