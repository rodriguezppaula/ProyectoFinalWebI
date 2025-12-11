using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal.Models;

namespace ProyectoFinal.Controllers
{
    public class TiquetesController : Controller
    {
        private readonly ProyectDBContext _context;

        public TiquetesController(ProyectDBContext context)
        {
            _context = context;
        }

        // GET: Tiquetes
        public async Task<IActionResult> Index()
        {
            var data = _context.Tiquetes
                .Include(t => t.Pasajero);

            return View(await data.ToListAsync());
        }

        // GET: Tiquetes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var tiquete = await _context.Tiquetes
                .Include(t => t.Pasajero)
                .FirstOrDefaultAsync(m => m.IdTiquete == id);

            if (tiquete == null)
                return NotFound();

            return View(tiquete);
        }

        // GET: Tiquetes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tiquetes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdTiquete,Destino,Origen,HoraSalida,Costo,IdPasajero,IdFactura")] Tiquete tiquete)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tiquete);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tiquete);
        }

        // GET: Tiquetes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var tiquete = await _context.Tiquetes
                .Include(t => t.Pasajero)
                .FirstOrDefaultAsync(m => m.IdTiquete == id);

            if (tiquete == null)
                return NotFound();

            return View(tiquete);
        }

        // POST: Tiquetes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdTiquete,Destino,Origen,HoraSalida,Costo,IdPasajero,IdFactura")] Tiquete tiquete)
        {
            if (id != tiquete.IdTiquete)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tiquete);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TiqueteExists(tiquete.IdTiquete))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(tiquete);
        }

        // GET: Tiquetes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var tiquete = await _context.Tiquetes
                .Include(t => t.Pasajero)
                .FirstOrDefaultAsync(m => m.IdTiquete == id);

            if (tiquete == null)
                return NotFound();

            return View(tiquete);
        }

        // POST: Tiquetes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tiquete = await _context.Tiquetes.FindAsync(id);
            if (tiquete != null)
            {
                _context.Tiquetes.Remove(tiquete);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TiqueteExists(int id)
        {
            return _context.Tiquetes.Any(e => e.IdTiquete == id);
        }
    }
}
