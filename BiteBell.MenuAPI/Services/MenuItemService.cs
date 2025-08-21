using BiteBell.MenuAPI.Data;
using BiteBell.MenuAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace BiteBell.MenuAPI.Services
{
    public class MenuItemService : IMenuItemService
    {
        private readonly MenuDbContext _context;

        public MenuItemService(MenuDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MenuItem>> GetAllMenuItemsAsync()
        {
            return await _context.MenuItems.ToListAsync();
        }

        public async Task<MenuItem?> GetMenuItemByIdAsync(int id)
        {
            return await _context.MenuItems.FindAsync(id);
        }

        public async Task CreateMenuItemAsync(MenuItem menuItem)
        {
            _context.MenuItems.Add(menuItem);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateMenuItemAsync(MenuItem menuItem)
        {
            var existing = await _context.MenuItems.FindAsync(menuItem.Id);
            if (existing == null) return false;

            existing.Name = menuItem.Name;
            existing.Description = menuItem.Description;
            existing.Price = menuItem.Price;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteMenuItemAsync(int id)
        {
            var existing = await _context.MenuItems.FindAsync(id);
            if (existing == null) return false;

            _context.MenuItems.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
