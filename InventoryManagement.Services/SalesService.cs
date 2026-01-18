using InventoryManagement.Data.Entities;
using InventoryManagement.Data.Repositories;
using InventoryManagement.Services.Interfaces;
using System.Threading.Tasks;

namespace InventoryManagement.Services
{
    public class SalesService : ISalesService
    {
        private readonly ISalesOrderRepository _salesRepo;
        private readonly IProductRepository _productRepo;
        private readonly IStockTransactionRepository _transactionRepo;

        public SalesService(ISalesOrderRepository salesRepo, IProductRepository productRepo, IStockTransactionRepository transactionRepo)
        {
            _salesRepo = salesRepo;
            _productRepo = productRepo;
            _transactionRepo = transactionRepo;
        }

        public async Task CreateSalesOrderAsync(SalesOrder order)
        {
            await _salesRepo.AddAsync(order);

            foreach (var detail in order.Details)
            {
                var product = await _productRepo.GetByIdAsync(detail.ProductId);
                if (product != null && product.CurrentStock >= detail.Quantity)
                {
                    product.CurrentStock -= detail.Quantity;
                    await _productRepo.UpdateAsync(product);

                    var transaction = new StockTransaction
                    {
                        ProductId = detail.ProductId,
                        Quantity = -detail.Quantity, // Negative for sale
                        TransactionType = "Sale"
                    };
                    await _transactionRepo.AddAsync(transaction);
                }
                else
                {
                    // Handle insufficient stock error (throw exception or log)
                    throw new Exception("Insufficient stock for product " + product.Name);
                }
            }
        }
        // Implement other CRUD
    }
}