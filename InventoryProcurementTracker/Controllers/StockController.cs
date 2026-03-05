using InventoryProcurementTracker.Data;
using InventoryProcurementTracker.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace InventoryProcurementTracker.Controllers
{
    public class StockController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StockController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Stocks.ToList());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Stock stock)
        {
            if (ModelState.IsValid)
            {
                _context.Stocks.Add(stock);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(stock);
        }

        public IActionResult Edit(int id)
        {
            var stock = _context.Stocks.Find(id);
            return View(stock);
        }

        [HttpPost]
        public IActionResult Edit(Stock stock)
        {
            if (ModelState.IsValid)
            {
                _context.Stocks.Update(stock);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(stock);
        }

        public IActionResult Delete(int id)
        {
            var stock = _context.Stocks.Find(id);
            _context.Stocks.Remove(stock);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
