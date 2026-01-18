using InventoryManagement.Data.Entities;
using System.Threading.Tasks;

namespace InventoryManagement.Services.Interfaces
{
    public interface ISalesService
    {
        Task CreateSalesOrderAsync(SalesOrder order);
        // Add other CRUD
    }
}