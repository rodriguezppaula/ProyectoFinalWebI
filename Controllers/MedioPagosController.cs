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
    public class MedioPagosController : Controller
    {
        private readonly ProyectDBContext _context;

        public MedioPagosController(ProyectDBContext context)
        {
            _context = context;
        }

        // GET: MedioPagoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.MedioPagos.ToListAsync());
        }

        // GET: MedioPagoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medioPago = await _context.MedioPagos
                .FirstOrDefaultAsync(m => m.IdMedioPago == id);
            if (medioPago == null)
            {
                return NotFound();
            }

            return View(medioPago);
        }

        // GET: MedioPagoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MedioPagoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdMedioPago,Tipo")] MedioPago medioPago)
        {
            if (ModelState.IsValid)
            {
                _context.Add(medioPago);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(medioPago);
        }

        // GET: MedioPagoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medioPago = await _context.MedioPagos.FindAsync(id);
            if (medioPago == null)
            {
                return NotFound();
            }
            return View(medioPago);
        }

        // POST: MedioPagoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdMedioPago,Tipo")] MedioPago medioPago)
        {
            if (id != medioPago.IdMedioPago)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(medioPago);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedioPagoExists(medioPago.IdMedioPago))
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
            return View(medioPago);
        }

        // GET: MedioPagoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medioPago = await _context.MedioPagos
                .FirstOrDefaultAsync(m => m.IdMedioPago == id);
            if (medioPago == null)
            {
                return NotFound();
            }

            return View(medioPago);
        }

        // POST: MedioPagoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medioPago = await _context.MedioPagos.FindAsync(id);
            if (medioPago != null)
            {
                _context.MedioPagos.Remove(medioPago);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MedioPagoExists(int id)
        {
            return _context.MedioPagos.Any(e => e.IdMedioPago == id);
        }
    }
}
