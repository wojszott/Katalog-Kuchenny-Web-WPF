using Microsoft.AspNetCore.Mvc;
using Szott.KatalogKuchenny.Web.Models;
using BlcInstance = Szott.KatalogKuchenny.BLC.BLC;

namespace Szott.KatalogKuchenny.Web.Controllers
{
    public class ProducersController : Controller
    {
        private readonly BlcInstance _blc;

        public ProducersController(BlcInstance blc)
        {
            _blc = blc;
        }

        public IActionResult Index()
        {
            var producers = _blc.Dao.GetAllProducers();
            return View(producers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ProducerDto());
        }

        [HttpPost]
        public IActionResult Create(ProducerDto producerDto)
        {
            if (!ModelState.IsValid)
            {
                return View(producerDto);
            }

            var producer = _blc.Dao.CreateNewProducer();
            producer.Name = producerDto.Name;
            producer.Country = producerDto.Country;

            _blc.Dao.AddProducer(producer);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                _blc.Dao.RemoveProducer(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Nie można usunąć producenta: " + ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
