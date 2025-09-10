using System.ComponentModel.DataAnnotations;

namespace BiteBell.API.Models
{
    public class InventoryDTO
    {
        public int InventoryId { get; set; }

        public string ItemName { get; set; }

        //[Required]
        public int ItemId { get; set; }  // 🔗 FK to MenuItem

        [Required]
        public bool IsAvailable { get; set; }

        public int StockCount { get; set; }
    }
}

