using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Data.Entities
{
    public class StockTransaction
    {
        [Key]
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public string TransactionType { get; set; } // "Purchase" or "Sale"
        public DateTime Date { get; set; } = DateTime.UtcNow;
    }
}