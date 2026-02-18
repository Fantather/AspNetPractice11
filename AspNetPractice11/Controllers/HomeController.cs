using AspNetPractice11.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace AspNetPractice11.Controllers
{
    public class HomeController : Controller
    {
        private static List<Product> _products = new();

        public IActionResult Index()
        {
            return View(_products);
        }

        [HttpGet]
        public IActionResult CreateProduct()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateProduct(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            _products.Add(product);
            return RedirectToAction("Index");
        }
    }
}
