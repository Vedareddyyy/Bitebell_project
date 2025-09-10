namespace BiteBell.Models
{
    public class Inventory
    {
        public int InventoryId { get; set; }
        public int ItemId { get; set; }    // 🔗 FK to MenuItem
        public bool IsAvailable { get; set; }
        public int StockCount { get; set; }

        
    }
}
