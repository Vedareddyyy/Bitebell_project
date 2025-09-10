using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BiteBell.Models
{
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }

        
        public int ItemId { get; set; }  // 🔗 FK to MenuItem

        [Required]
        public bool IsAvailable { get; set; }

        public int StockCount { get; set; }
    }
}
