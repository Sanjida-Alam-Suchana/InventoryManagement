using InventoryManagement.Data.Entities;
using System.Threading.Tasks;

namespace InventoryManagement.Services.Interfaces
{
    public interface IPurchaseService
    {
        Task CreatePurchaseOrderAsync(PurchaseOrder order);
        // Add other CRUD as needed
    }
}