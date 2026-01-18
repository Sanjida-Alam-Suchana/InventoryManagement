using InventoryManagement.Data.Entities;

namespace InventoryManagement.Data.Repositories
{
    public class StockTransactionRepository : Repository<StockTransaction>, IStockTransactionRepository
    {
        public StockTransactionRepository(InventoryDbContext context) : base(context) { }
    }
}