using Day06Lab.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Day06Lab.Controllers
{
    public class CategoryController : Controller
    {
        private static List<Category> categories = new List<Category>
        {
            new Category { Id = 1, Name = "Điện thoại" },
            new Category { Id = 2, Name = "Laptop" }
        };
        // GET: CategoryController
        public IActionResult Index()
        {
            return View(categories);
        }

        [HttpGet]
        // GET: CategoryController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CategoryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Category cat)
        {
            cat.Id = categories.Count > 0 ? categories.Max(c => c.Id) + 1 : 1;
            categories.Add(cat);
            return View("Index",categories);
        }

        [HttpGet]
        // GET: CategoryController/Edit/5
        public IActionResult Edit(int id)
        {
            var cat = categories.FirstOrDefault(c => c.Id == id);
            if (cat == null) return NotFound();
            return View(cat);
        }

        // POST: CategoryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category cat)
        {
            var c = categories.FirstOrDefault(x => x.Id == cat.Id);
            if (c != null)
            {
                c.Name = cat.Name;
            }
            return View("Index",categories);
        }

        [HttpGet]
        // GET: CategoryController/Delete/5
        public IActionResult Delete(int id)
        {
            var cat = categories.FirstOrDefault(c => c.Id == id);
            if (cat == null) return NotFound();
            return View(cat);
        }

        // POST: CategoryController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var cat = categories.FirstOrDefault(c => c.Id == id);
            if (cat != null) categories.Remove(cat);
            return View("Index",categories);
        }

        public static List<Category> GetCategories() => categories;
    }
}
