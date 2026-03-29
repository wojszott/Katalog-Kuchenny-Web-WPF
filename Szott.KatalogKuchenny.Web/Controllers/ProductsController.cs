using Microsoft.AspNetCore.Mvc;
using Szott.KatalogKuchenny.Web.Models;
using BlcInstance = Szott.KatalogKuchenny.BLC.BLC;

namespace Szott.KatalogKuchenny.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly BlcInstance _blc;

        public ProductsController(BlcInstance blc)
        {
            _blc = blc;
        }

        public IActionResult Index(string searchString)
        {
            var products = _blc.Dao.GetAllProducts();

            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => p.ModelName.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }

            return View(products);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Producers = _blc.Dao.GetAllProducers();
            return View();
        }

        [HttpPost]
        public IActionResult Create(ProductDto productDto)
        {
            if (ModelState.IsValid)
            {
                var product = _blc.Dao.CreateNewProduct();
                product.ModelName = productDto.ModelName;
                product.Price = productDto.Price;
                product.Category = productDto.Category;
                product.ProducerId = productDto.ProducerId;

                _blc.Dao.AddProduct(product);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Producers = _blc.Dao.GetAllProducers();
            return View();
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _blc.Dao.RemoveProduct(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Błąd podczas usuwania: " + ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _blc.Dao.GetAllProducts().FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            ViewBag.Producers = _blc.Dao.GetAllProducers();
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(int id, ProductDto productDto)
        {
            if (ModelState.IsValid)
            {
                var product = _blc.Dao.GetAllProducts().FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    product.ModelName = productDto.ModelName;
                    product.Category = productDto.Category;
                    product.Price = productDto.Price;
                    product.ProducerId = productDto.ProducerId;

                    _blc.Dao.UpdateProduct(product);
                    return RedirectToAction(nameof(Index));
                }
                return NotFound();
            }

            ViewBag.Producers = _blc.Dao.GetAllProducers();
            return View(productDto);
        }
    }
}
