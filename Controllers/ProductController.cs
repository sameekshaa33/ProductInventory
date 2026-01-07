using Microsoft.AspNetCore.Mvc;
using ProductInventory.Models;
using System.Collections.Generic;
using System.Linq;

namespace ProductInventory.Controllers
{
    public class ProductController : Controller
    {
        // In-memory data (no database)
        static List<Product> products = new List<Product>();

        // READ: Show all products
        public IActionResult Index()
        {
            return View(products);
        }

        // CREATE: Show form
        public IActionResult Create()
        {
            return View();
        }

        // CREATE: Save product
        [HttpPost]
        public IActionResult Create(Product product)
        {
            products.Add(product);
            return RedirectToAction("Index");
        }

        // UPDATE: Show edit form
        public IActionResult Edit(int id)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);
            return View(product);
        }

        // UPDATE: Save changes
        [HttpPost]
        public IActionResult Edit(Product product)
        {
            var existing = products.FirstOrDefault(p => p.ProductId == product.ProductId);

            if (existing != null)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
                existing.Quantity = product.Quantity;
                existing.Category = product.Category;
            }

            return RedirectToAction("Index");
        }

        // DELETE: Remove product
        public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.ProductId == id);

            if (product != null)
            {
                products.Remove(product);
            }

            return RedirectToAction("Index");
        }
    }
}
