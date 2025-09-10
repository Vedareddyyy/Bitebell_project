using BiteBell.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace BiteBell.Controllers
{
    public class MenuItemInventoryController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public MenuItemInventoryController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var menuClient = _httpClientFactory.CreateClient();
            menuClient.BaseAddress = new Uri("https://localhost:7013/");

            var inventoryClient = _httpClientFactory.CreateClient();
            inventoryClient.BaseAddress = new Uri("https://localhost:7107/");

            var menuItems = await menuClient.GetFromJsonAsync<List<MenuItem>>("api/MenuItem") ?? new List<MenuItem>();
            var inventoryItems = await inventoryClient.GetFromJsonAsync<List<Inventory>>("api/Inventory") ?? new List<Inventory>();

            var menuItemInventoryList = (from menuItem in menuItems
                                         join inventory in inventoryItems
                                         on menuItem.ItemId equals inventory.ItemId
                                         select new MenuItemInventoryDTO
                                         {
                                             ItemId = menuItem.ItemId,
                                             Name = menuItem.Name,
                                             Description = menuItem.Description,
                                             Price = menuItem.Price,
                                             Category = menuItem.Category,
                                             IsAvailable = inventory.IsAvailable,
                                             StockCount = inventory.StockCount,
                                             ImageUrl = menuItem.ImageUrl
                                         }).ToList();

            return View(menuItemInventoryList);
        }
        public IActionResult Create()
        {
            return View();
        }


       
        [HttpPost]
        public async Task<IActionResult> Create(MenuItemInventoryDTO menuItemInventory)
        {
            if (!ModelState.IsValid) return View(menuItemInventory);

            
            string message = "Menu item created.";
           
            var menuItemModel = new MenuItem
            {
                Name = menuItemInventory.Name,
                Description = menuItemInventory.Description,
                Price = menuItemInventory.Price,
                Category = menuItemInventory.Category,
                ImageUrl = menuItemInventory.ImageUrl
            };
            // int generatedId = menuItemInventory.ItemId;
            int itemId = 0;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7013/");
                var response = await client.PostAsJsonAsync("api/MenuItem", menuItemModel);
            
                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        
                        if (int.TryParse(result, out var id))
                        {
                            itemId = id;
                            ViewBag.Message = $"New Record ID: {itemId}";
                        }
                        else
                        {
                            ViewBag.Message = $"Unexpected response: {result}";
                        }

                    }

                    catch
                    {
                        ViewBag.Message = "Error parsing response from MenuItem API.";
                    }

                }
                else
                {
                    ViewBag.Message = "Error occurred while creating the menu item.";
                    return View(menuItemInventory);
                }
            }

            var inventoryModel = new Inventory
            {
                ItemId = itemId,
                StockCount = menuItemInventory.StockCount,
                IsAvailable = menuItemInventory.IsAvailable
            };

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7107/");
                var response = await client.PostAsJsonAsync("api/Inventory", inventoryModel);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Message = "Error occurred while creating the inventory record.";
                    return View(menuItemInventory);
                }
            }
        }


        public async Task<IActionResult> Edit(int id)
        {
            // Fetch MenuItem details
            MenuItem menuItem = null;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7013/");
                var response = await client.GetAsync($"api/MenuItem/{id}");
                if (response.IsSuccessStatusCode)
                {
                    menuItem = await response.Content.ReadFromJsonAsync<MenuItem>();
                }
            }

            // Fetch Inventory details
            Inventory inventory = null;
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7107/");
                var response = await client.GetAsync($"api/Inventory/{id}");
                if (response.IsSuccessStatusCode)
                {
                    inventory = await response.Content.ReadFromJsonAsync<Inventory>();
                }
            }

            if (menuItem == null || inventory == null)
            {
                return NotFound();
            }

            // Combine both into DTO
            var dto = new MenuItemInventoryDTO
            {
                ItemId = menuItem.ItemId,
                Name = menuItem.Name,
                Description = menuItem.Description,
                Price = menuItem.Price,
                Category = menuItem.Category,
                ImageUrl = menuItem.ImageUrl,
                StockCount = inventory.StockCount,
                IsAvailable = inventory.IsAvailable
            };

            return View(dto);
        }

        [HttpPut]

        public async Task<IActionResult> Edit(int id, MenuItemInventoryDTO menuItemInventory)
        {
            if (id != menuItemInventory.ItemId || !ModelState.IsValid)
                return BadRequest("Invalid data.");
            var menuItemModel = new MenuItem
            {
                ItemId = menuItemInventory.ItemId,
                Name = menuItemInventory.Name,
                Description = menuItemInventory.Description,
                Price = menuItemInventory.Price,
                Category = menuItemInventory.Category,
                ImageUrl = menuItemInventory.ImageUrl
            };
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7013/"); 
                var response = await client.PutAsJsonAsync($"api/MenuItem/{id}", menuItemModel);
                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, "Error updating menu item.");
            }
            var inventoryModel = new Inventory
            {
                ItemId = menuItemInventory.ItemId,
                StockCount = menuItemInventory.StockCount,
                IsAvailable = menuItemInventory.IsAvailable
            };
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7107/");
                var response = await client.PutAsJsonAsync($"api/Inventory/{id}", inventoryModel);
                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode, "Error updating inventory.");
            }
            return RedirectToAction("Index");
        }
    }
}