using Day06Lab.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Day06Lab.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "iPhone 17", Price = 62000000, SalePrice = 0.1f,  Image = "/iphone-17-pro-256-gb.png", Description = "Điện thoại cao cấp", Category = "Điện thoại" },
            new Product { Id = 2, Name = "Macbook Pro", Price = 36000000, SalePrice = 0.05f,  Image = "/macbook_pro.jpg", Description = "Laptop cao cấp", Category = "Laptop" }
        };
        // GET: ProductController
        public IActionResult Index()
        {
            return View(products);
        }

        // GET: ProductController/Details/5
        public IActionResult Details(int id)
        {
            var p = products.FirstOrDefault(x => x.Id == id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpGet]
        // GET: ProductController/Create
        public IActionResult Create()
        {
            ViewBag.Categories = CategoryController.GetCategories();
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product p)
        {
            p.Id = products.Count > 0 ? products.Max(x => x.Id) + 1 : 1;
            products.Add(p);
            return View("Index", products);
        }

        [HttpGet]
        // GET: ProductController/Edit/5
        public IActionResult Edit(int id)
        {
            var p = products.FirstOrDefault(x => x.Id == id);
            if (p == null) return NotFound();

            ViewBag.Categories = CategoryController.GetCategories();
            return View(p);
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Product p)
        {
            var product = products.FirstOrDefault(x => x.Id == p.Id);
            if(product != null)
            {
                product.Name = p.Name;
                product.Price = p.Price;
                product.SalePrice = p.SalePrice;
                product.Description = p.Description;
                product.Category = p.Category;           
            }
            return View("Index", products);
        }

        [HttpGet]
        // GET: ProductController/Delete/5
        public IActionResult Delete(int id)
        {
            var p = products.FirstOrDefault(x => x.Id == id);
            if (p == null) return NotFound();
            return View(p);
        }

        // POST: ProductController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var p = products.FirstOrDefault(x => x.Id == id);
            if (p != null) products.Remove(p);
            return View("Index",products);
        }
    }
}
