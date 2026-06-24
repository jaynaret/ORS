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
    public class UploadFileCargoesController : Controller
    {
        private readonly ORS_WebContext _context;

        public UploadFileCargoesController(ORS_WebContext context)
        {
            _context = context;
        }

        // GET: UploadFileCargoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.UploadFileCargo.ToListAsync());
        }

        // GET: UploadFileCargoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var uploadFileCargo = await _context.UploadFileCargo
                .FirstOrDefaultAsync(m => m.Id == id);
            if (uploadFileCargo == null)
            {
                return NotFound();
            }

            return View(uploadFileCargo);
        }

        // GET: UploadFileCargoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: UploadFileCargoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TransNum,UploadBy,FileLink,DateUploaded")] UploadFileCargo uploadFileCargo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(uploadFileCargo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(uploadFileCargo);
        }

        // GET: UploadFileCargoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var uploadFileCargo = await _context.UploadFileCargo.FindAsync(id);
            if (uploadFileCargo == null)
            {
                return NotFound();
            }
            return View(uploadFileCargo);
        }

        // POST: UploadFileCargoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TransNum,UploadBy,FileLink,DateUploaded")] UploadFileCargo uploadFileCargo)
        {
            if (id != uploadFileCargo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(uploadFileCargo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UploadFileCargoExists(uploadFileCargo.Id))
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
            return View(uploadFileCargo);
        }

        // GET: UploadFileCargoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var uploadFileCargo = await _context.UploadFileCargo
                .FirstOrDefaultAsync(m => m.Id == id);
            if (uploadFileCargo == null)
            {
                return NotFound();
            }

            return View(uploadFileCargo);
        }

        // POST: UploadFileCargoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var uploadFileCargo = await _context.UploadFileCargo.FindAsync(id);
            if (uploadFileCargo != null)
            {
                _context.UploadFileCargo.Remove(uploadFileCargo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UploadFileCargoExists(int id)
        {
            return _context.UploadFileCargo.Any(e => e.Id == id);
        }
    }
}
