using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Soqia_Application.Data;
using Soqia_Application.Models;

namespace Soqia_Application.Controllers
{
    public class TanksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TanksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Tanks
        public async Task<IActionResult> Index()
        {
            var tanks = await _context.Tanks.Include(t => t.Area).ToListAsync();
            return View(tanks);
        }

        // GET: Tanks/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var tank = await _context.Tanks
                .Include(t => t.Area)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (tank == null) return NotFound();

            return View(tank);
        }

        // GET: Tanks/Create
        public IActionResult Create()
        {
            ViewBag.AreaId = new SelectList(_context.Areas, "Id", "Name");
            return View();
        }

        // POST: Tanks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tank tank)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tank);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.AreaId = new SelectList(_context.Areas, "Id", "Name", tank.AreaId);
            return View(tank);
        }

        // GET: Tanks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var tank = await _context.Tanks.FindAsync(id);
            if (tank == null) return NotFound();

            ViewBag.AreaId = new SelectList(_context.Areas, "Id", "Name", tank.AreaId);
            return View(tank);
        }

        // POST: Tanks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Tank tank)
        {
            if (id != tank.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tank);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Tanks.Any(e => e.Id == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.AreaId = new SelectList(_context.Areas, "Id", "Name", tank.AreaId);
            return View(tank);
        }

        // GET: Tanks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var tank = await _context.Tanks
                .Include(t => t.Area)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (tank == null) return NotFound();

            return View(tank);
        }

        // POST: Tanks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tank = await _context.Tanks.FindAsync(id);
            if (tank != null)
            {
                _context.Tanks.Remove(tank);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
