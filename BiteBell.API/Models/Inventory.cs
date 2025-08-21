using System.ComponentModel.DataAnnotations;

namespace BiteBell.Models
{
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }

        [Required]
        public int ItemId { get; set; }  // 🔗 FK to MenuItem

        [Required]
        public bool IsAvailable { get; set; }

        public int StockCount { get; set; }
    }
}
