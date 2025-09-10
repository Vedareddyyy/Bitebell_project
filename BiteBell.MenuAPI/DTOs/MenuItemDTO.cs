using System.ComponentModel.DataAnnotations;

namespace BiteBell.MenuAPI.Models
{
    public class MenuItemDTO
    {
        [Key]
        public int ItemId { get; set; }

        [Required]
        public required string Name { get; set; }

        public required string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }

        public required string Category { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}
