using InventoryManagement.Data.Entities;

namespace InventoryManagement.Data.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(InventoryDbContext context) : base(context) { }
    }
}