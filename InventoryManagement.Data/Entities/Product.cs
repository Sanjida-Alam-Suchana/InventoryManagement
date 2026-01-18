using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Data.Entities
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Description { get; set; }
        [Required]
        public decimal Price { get; set; }
        public int CurrentStock { get; set; } = 0; // Default to 0
    }
}