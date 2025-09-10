using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using BiteBell.Models;
using BiteBell.Data;
using BiteBell.API.Models;

namespace BiteBell.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly AppDbContext _context;

        public InventoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<InventoryDTO>> GetAll()
        {
            var list = await _context.Inventories.ToListAsync();
           

            var inventoryDtoList = new List<InventoryDTO>();
            foreach (var item in list)
            {
                var menuitem = await _context.MenuItems.FindAsync(item.ItemId);
                InventoryDTO dto = new InventoryDTO();
                dto.InventoryId = item.InventoryId;
                dto.ItemId = item.ItemId;
                dto.StockCount = item.StockCount;
                dto.IsAvailable = item.IsAvailable;
                dto.ItemName = menuitem?.Name;
                inventoryDtoList.Add(dto);
            }
            return inventoryDtoList;
        }

        public async Task<InventoryDTO?> GetById(int id)
        {
            var item = await _context.MenuItems.FindAsync(id);

            var inventoryitems = await _context.Inventories.FirstOrDefaultAsync(MenuItem => MenuItem.ItemId == id);
            InventoryDTO dto = new InventoryDTO();
            dto.InventoryId = inventoryitems.InventoryId;
            dto.ItemId = item.ItemId;
            dto.StockCount = inventoryitems.StockCount;
            dto.IsAvailable = inventoryitems.IsAvailable;
            dto.ItemName = item.Name;  

            return dto;
        }

        public async Task Add(Inventory inventory)
        {
            await _context.Inventories.AddAsync(inventory);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Inventory inventory)
        {
            _context.Inventories.Update(inventory);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var inventory = await _context.Inventories.FindAsync(id);
            if (inventory != null)
            {
                _context.Inventories.Remove(inventory);
                await _context.SaveChangesAsync();
            }
        }
    }
}
