using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Soqia_Application.Data;
using Soqia_Application.Models;

namespace Soqia_Application.Controllers
{
    public class DeliveryTasksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DeliveryTasksController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var tasks = await _context.DeliveryTasks
                .Include(t => t.Driver)
                .Include(t => t.Order)
                .ToListAsync();
            return View(tasks);
        }

        public IActionResult Create()
        {
            ViewBag.DriverId = new SelectList(_context.Drivers, "Id", "FullName");
            ViewBag.OrderId = new SelectList(_context.Orders, "Id", "Id");
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(DeliveryTask task)
        {
            if (ModelState.IsValid)
            {
                _context.Add(task);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(task);
        }

        public async Task<IActionResult> Details(int id)
        {
            var task = await _context.DeliveryTasks
                .Include(t => t.Driver)
                .Include(t => t.Order)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null) return NotFound();
            return View(task);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var task = await _context.DeliveryTasks.FindAsync(id);
            if (task == null) return NotFound();

            ViewBag.DriverId = new SelectList(_context.Drivers, "Id", "FullName", task.DriverId);
            ViewBag.OrderId = new SelectList(_context.Orders, "Id", "Id", task.OrderId);
            return View(task);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(DeliveryTask task)
        {
            if (ModelState.IsValid)
            {
                _context.Update(task);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(task);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var task = await _context.DeliveryTasks
                .Include(t => t.Driver)
                .Include(t => t.Order)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null) return NotFound();
            return View(task);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var task = await _context.DeliveryTasks.FindAsync(id);
            if (task == null) return NotFound();

            _context.DeliveryTasks.Remove(task);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
