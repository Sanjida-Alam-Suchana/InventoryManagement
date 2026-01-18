using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace InventoryManagement.Data.Entities
{
    public class SalesOrder
    {
        [Key]
        public int Id { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public string CustomerName { get; set; } // Minimal, no full Customer entity
        public List<SalesOrderDetail> Details { get; set; } = new List<SalesOrderDetail>();
    }

    public class SalesOrderDetail
    {
        [Key]
        public int Id { get; set; }
        public int SalesOrderId { get; set; }
        public SalesOrder SalesOrder { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}