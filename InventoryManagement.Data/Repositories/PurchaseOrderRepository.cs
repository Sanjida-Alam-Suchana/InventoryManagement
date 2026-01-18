using InventoryManagement.Data.Entities;

namespace InventoryManagement.Data.Repositories
{
    public class PurchaseOrderRepository : Repository<PurchaseOrder>, IPurchaseOrderRepository
    {
        public PurchaseOrderRepository(InventoryDbContext context) : base(context) { }
    }
}