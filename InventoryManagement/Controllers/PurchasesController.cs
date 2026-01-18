using InventoryManagement.Data.Entities;
using InventoryManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore; // For includes

namespace InventoryManagement.Web.Controllers
{
    public class PurchasesController : Controller
    {
        private readonly IPurchaseService _purchaseService;
        private readonly IProductService _productService; // To show products in view

        public PurchasesController(IPurchaseService purchaseService, IProductService productService)
        {
            _purchaseService = purchaseService;
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            // Assume you have GetAll in service
            // For simplicity, inject DbContext temporarily or add to service
            // Let's add to service later if needed
            return View(); // Implement list view similarly
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Products = await _productService.GetAllAsync(); // For dropdown
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(PurchaseOrder order)
        {
            if (ModelState.IsValid)
            {
                await _purchaseService.CreatePurchaseOrderAsync(order);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Products = await _productService.GetAllAsync();
            return View(order);
        }
        // Add Edit, Delete, Details similarly
    }
}