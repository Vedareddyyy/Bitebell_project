using System.ComponentModel.DataAnnotations;

namespace BiteBell.InventoryAPI.DTOs
{
    // Match the response coming from Main API
    public class InventoryDTO
    {
        public int InventoryId { get; set; }

        public int ItemId { get; set; }

        public bool IsAvailable { get; set; }

        public int StockCount { get; set; }

        public string ItemName { get; set; }
    }

    // Input DTO for creating/updating inventory
    public class InventoryCreateDTO
    {
        [Required]
        public int ItemId { get; set; }

        [Required]
        public bool IsAvailable { get; set; }

        public int StockCount { get; set; }
    }
}
