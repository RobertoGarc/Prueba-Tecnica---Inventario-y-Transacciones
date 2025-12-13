using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace ProductService.Models
{
    public class Product
    {
        public int Id {get;set;}

        [Required, MaxLength(200)]
        public string Name {get;set;} = null!;

        public string? Description {get;set;}

        [MaxLength(100)]
        public string? Category {get;set;}
        [MaxLength(1000)]
        public string? ImageUrl {get;set;}
        public decimal Price {get;set;}
        public int Stock {get;set;}

        public DateTime CreatedAt {get;set;} = DateTime.UtcNow;
        public DateTime? UpdatedAt {get;set;}
    }
}