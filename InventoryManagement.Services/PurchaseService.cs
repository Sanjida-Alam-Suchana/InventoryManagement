using InventoryManagement.Data.Entities;
using InventoryManagement.Data.Repositories;
using InventoryManagement.Services.Interfaces;
using System.Threading.Tasks;

namespace InventoryManagement.Services
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IPurchaseOrderRepository _purchaseRepo;
        private readonly IProductRepository _productRepo;
        private readonly IStockTransactionRepository _transactionRepo;

        public PurchaseService(IPurchaseOrderRepository purchaseRepo, IProductRepository productRepo, IStockTransactionRepository transactionRepo)
        {
            _purchaseRepo = purchaseRepo;
            _productRepo = productRepo;
            _transactionRepo = transactionRepo;
        }

        public async Task CreatePurchaseOrderAsync(PurchaseOrder order)
        {
            await _purchaseRepo.AddAsync(order);

            foreach (var detail in order.Details)
            {
                var product = await _productRepo.GetByIdAsync(detail.ProductId);
                if (product != null)
                {
                    product.CurrentStock += detail.Quantity;
                    await _productRepo.UpdateAsync(product);

                    var transaction = new StockTransaction
                    {
                        ProductId = detail.ProductId,
                        Quantity = detail.Quantity,
                        TransactionType = "Purchase"
                    };
                    await _transactionRepo.AddAsync(transaction);
                }
            }
        }
        // Implement other CRUD similarly, e.g., GetAll, Delete, etc.
    }
}