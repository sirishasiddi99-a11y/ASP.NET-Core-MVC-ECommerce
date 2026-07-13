using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication11.Models
{
    public class Products3
    {
        public int Id { get; set; }

        public string? ProductName { get; set; }

        public string? Category { get; set; }

        public string? Brand { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string? Status { get; set; }

        public string? Description { get; set; }

        public string? ProductImage { get; set; }
        public DateTime CreatedDate { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}