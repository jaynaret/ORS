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
    public class InvoicePackingsController : Controller
    {
        private readonly ORS_WebContext _context;

        public InvoicePackingsController(ORS_WebContext context)
        {
            _context = context;
        }

        // GET: InvoicePackings
        public async Task<IActionResult> Index()
        {
            return View(await _context.InvoicePacking.ToListAsync());
        }

        // GET: InvoicePackings/Details/5
        [HttpGet("InvoicePackings/Details/{transNum}")]
        public async Task<IActionResult> Details(string transNum)
        {
            if (transNum == null)
            {
                return NotFound();
            }

            var invoicePacking = await _context.InvoicePacking
                .FirstOrDefaultAsync(m => m.TransNum == transNum);
            if (invoicePacking == null)
            {
                return NotFound();
            }

            return View(invoicePacking);
        }

        // GET: InvoicePackings/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: InvoicePackings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TransNum,FileLink,PEZAIncharge,DateUploaded")] InvoicePacking invoicePacking)
        {
            if (ModelState.IsValid)
            {
                _context.Add(invoicePacking);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(invoicePacking);
        }

        // GET: InvoicePackings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invoicePacking = await _context.InvoicePacking.FindAsync(id);
            if (invoicePacking == null)
            {
                return NotFound();
            }
            return View(invoicePacking);
        }

        // POST: InvoicePackings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TransNum,FileLink,PEZAIncharge,DateUploaded")] InvoicePacking invoicePacking)
        {
            if (id != invoicePacking.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(invoicePacking);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InvoicePackingExists(invoicePacking.Id))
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
            return View(invoicePacking);
        }

        // GET: InvoicePackings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invoicePacking = await _context.InvoicePacking
                .FirstOrDefaultAsync(m => m.Id == id);
            if (invoicePacking == null)
            {
                return NotFound();
            }

            return View(invoicePacking);
        }

        // POST: InvoicePackings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var invoicePacking = await _context.InvoicePacking.FindAsync(id);
            if (invoicePacking != null)
            {
                _context.InvoicePacking.Remove(invoicePacking);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InvoicePackingExists(int id)
        {
            return _context.InvoicePacking.Any(e => e.Id == id);
        }
    }
}
