using InventoryManagement.Data.Entities;

namespace InventoryManagement.Data.Repositories
{
    public class SalesOrderRepository : Repository<SalesOrder>, ISalesOrderRepository
    {
        public SalesOrderRepository(InventoryDbContext context) : base(context) { }
    }
}