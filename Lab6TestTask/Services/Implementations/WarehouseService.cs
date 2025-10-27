using Lab6TestTask.Data;
using Lab6TestTask.Models;
using Lab6TestTask.Services.Interfaces;
using Lab6TestTask.Enums;
using Microsoft.EntityFrameworkCore;

namespace Lab6TestTask.Services.Implementations
{
    /// <summary>
    /// WarehouseService.
    /// Implement methods here.
    /// </summary>
    public class WarehouseService : IWarehouseService
    {
        private readonly ApplicationDbContext _dbContext;

        public WarehouseService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Returns a Warehouse with the highest total value of products that are ReadyForDistribution
        public async Task<Warehouse> GetWarehouseAsync()
        {
            return await _dbContext.Warehouses
                .OrderByDescending(w => w.Products
                    .Where(p => p.Status == ProductStatus.ReadyForDistribution)
                    .Sum(p => p.Price * p.Quantity))
                .FirstOrDefaultAsync();
        }

        // Returns Warehouses that received products in the second quarter of 2025
        public async Task<IEnumerable<Warehouse>> GetWarehousesAsync()
        {
            return await _dbContext.Warehouses
                .Where(w => w.Products.Any(p =>
                    p.ReceivedDate.Year == 2025 &&
                    p.ReceivedDate.Month >= 4 &&
                    p.ReceivedDate.Month <= 6))
                .ToListAsync();
        }
    }
}