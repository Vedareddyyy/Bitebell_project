using Microsoft.EntityFrameworkCore;
using BiteBell.OrderItemAPI.Data;
using BiteBell.OrderItemAPI.Interfaces;
using BiteBell.OrderItemAPI.Repositories;
using BiteBell.OrderItemAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Register DB context
builder.Services.AddDbContext<OrderItemDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repositories
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();

// Register Services
builder.Services.AddScoped<IOrderItemService, OrderItemService>();

builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
