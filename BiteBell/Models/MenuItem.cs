using System.ComponentModel.DataAnnotations;

namespace BiteBell.Models
{
    public class MenuItem
    {
        public int ItemId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        [Required]
        public string Category { get; set; }
    }
}
