using System.ComponentModel.DataAnnotations;

namespace BiteBell.Models
{
    public class MenuItemInventoryDTO
    {
        public int ItemId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Required]
        public string Category { get; set; }

        public bool IsAvailable { get; set; } = true;

        public int InventoryId { get; set; }

        public int StockCount { get; set; }

        public string? ImageUrl { get; set; }
    }

}
