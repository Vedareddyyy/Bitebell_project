using System.ComponentModel.DataAnnotations;

namespace BiteBell.Models
{
    public class MenuItem
    {
        [Key]
        public int ItemId { get; set; }

        [Required]
        public required string Name { get; set; }

        public required string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public required string Category { get; set; }

        public string? ImageUrl { get; set; }

        //public bool IsAvailable { get; set; } = true;

        //[Required]
        //public Guid OwnerId { get; set; } // FK → User (admin)
    }
}
