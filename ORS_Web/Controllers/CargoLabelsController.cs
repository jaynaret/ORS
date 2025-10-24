using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ORS_Web.Data;
using ORS_Web.Models;

namespace ORS_Web.Controllers
{
    public class CargoLabelsController : Controller
    {
        private readonly ORS_WebContext _context;

        public CargoLabelsController(ORS_WebContext context)
        {
            _context = context;
        }

        // GET: CargoLabels
        public async Task<IActionResult> Index()
        {
            return View(await _context.CargoLabel.ToListAsync());
        }

        // GET: CargoLabels/Details/5
        [HttpGet("CargoLabels/Details/{transNum}")]
        public async Task<IActionResult> Details(string transNum)
        {
            if (transNum == null)
            {
                return NotFound();
            }

            var cargoLabel = await _context.CargoLabel
                .OrderByDescending(m => m.Id)
                .FirstOrDefaultAsync(m => m.TransNum == transNum);
            if (cargoLabel == null)
            {
                return NotFound();
            }

            return View(cargoLabel);
        }

        // GET: CargoLabels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CargoLabels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TransNum,FileLink,PEZAIncharge,DateUploaded")] CargoLabel cargoLabel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cargoLabel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cargoLabel);
        }

        // GET: CargoLabels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cargoLabel = await _context.CargoLabel.FindAsync(id);
            if (cargoLabel == null)
            {
                return NotFound();
            }
            return View(cargoLabel);
        }

        // POST: CargoLabels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TransNum,FileLink,PEZAIncharge,DateUploaded")] CargoLabel cargoLabel)
        {
            if (id != cargoLabel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cargoLabel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CargoLabelExists(cargoLabel.Id))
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
            return View(cargoLabel);
        }

        // GET: CargoLabels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cargoLabel = await _context.CargoLabel
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cargoLabel == null)
            {
                return NotFound();
            }

            return View(cargoLabel);
        }

        // POST: CargoLabels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cargoLabel = await _context.CargoLabel.FindAsync(id);
            if (cargoLabel != null)
            {
                _context.CargoLabel.Remove(cargoLabel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CargoLabelExists(int id)
        {
            return _context.CargoLabel.Any(e => e.Id == id);
        }
    }
}
