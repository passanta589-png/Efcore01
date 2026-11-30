using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Efcore01.Model
{
    [Table("Authors")]
    internal class Authors
    {
        [Key]
        public int AuthorId { get; set; }
        [Required, MaxLength(50)]
        public string FrstName { get; set; }
        [MaxLength(50)]
        public string? LastName { get; set; }
        [Required, MaxLength(50)]
        public string Email { get; set; }
        [Required, MaxLength(200)]
        public string ShortBiography { get; set; }
        [Required, MaxLength(50)]
        public string DateOfBirth { get; set; }
        
    }
}
