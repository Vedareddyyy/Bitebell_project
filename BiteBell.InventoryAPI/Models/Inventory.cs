namespace BiteBell.InventoryAPI.Models
{
    public class Inventory
    {
        public int Id { get; set; }
        public int MenuItemId { get; set; }
        public int Quantity { get; set; }

        // Optional navigation (if needed later)
        // public MenuItem MenuItem { get; set; }
    }

}
