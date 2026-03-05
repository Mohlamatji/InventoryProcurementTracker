using InventoryProcurementTracker.Data;
using InventoryProcurementTracker.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace InventoryProcurementTracker.Controllers
{
    public class ProcurementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProcurementController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Procurements.ToList());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Procurement procurement)
        {
            if (ModelState.IsValid)
            {
                _context.Procurements.Add(procurement);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(procurement);
        }

        public IActionResult Edit(int id)
        {
            var procurement = _context.Procurements.Find(id);
            return View(procurement);
        }

        [HttpPost]
        public IActionResult Edit(Procurement procurement)
        {
            if (ModelState.IsValid)
            {
                _context.Procurements.Update(procurement);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(procurement);
        }

        public IActionResult Delete(int id)
        {
            var procurement = _context.Procurements.Find(id);
            _context.Procurements.Remove(procurement);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
