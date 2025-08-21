using BiteBell.InventoryAPI.Data;
using BiteBell.InventoryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BiteBell.InventoryAPI.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly InventoryDbContext _context;

        public InventoryService(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Inventory>> GetAllInventoriesAsync()
        {
            return await _context.Inventories.ToListAsync();
        }

        public async Task<Inventory?> GetInventoryByIdAsync(int id)
        {
            return await _context.Inventories.FindAsync(id);
        }

        public async Task<Inventory> CreateInventoryAsync(Inventory inventory)
        {
            _context.Inventories.Add(inventory);
            await _context.SaveChangesAsync();
            return inventory;
        }

        public async Task<bool> UpdateInventoryAsync(Inventory inventory)
        {
            var existing = await _context.Inventories.FindAsync(inventory.Id);
            if (existing == null)
                return false;

            existing.MenuItemId = inventory.MenuItemId;
            existing.Quantity = inventory.Quantity;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteInventoryAsync(int id)
        {
            var inventory = await _context.Inventories.FindAsync(id);
            if (inventory == null)
                return false;

            _context.Inventories.Remove(inventory);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
