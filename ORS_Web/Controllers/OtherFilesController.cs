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
    public class OtherFilesController : Controller
    {
        private readonly ORS_WebContext _context;

        public OtherFilesController(ORS_WebContext context)
        {
            _context = context;
        }

        // GET: OtherFiles
        public async Task<IActionResult> Index()
        {
            return View(await _context.OtherFiles.ToListAsync());
        }

        // GET: OtherFiles/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var otherFiles = await _context.OtherFiles
                .FirstOrDefaultAsync(m => m.Id == id);
            if (otherFiles == null)
            {
                return NotFound();
            }

            return View(otherFiles);
        }

        // GET: OtherFiles/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: OtherFiles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TransNum,FileLink,UploadBy,DateUploaded")] OtherFiles otherFiles)
        {
            if (ModelState.IsValid)
            {
                _context.Add(otherFiles);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(otherFiles);
        }

        // GET: OtherFiles/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var otherFiles = await _context.OtherFiles.FindAsync(id);
            if (otherFiles == null)
            {
                return NotFound();
            }
            return View(otherFiles);
        }

        // POST: OtherFiles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,TransNum,FileLink,UploadBy,DateUploaded")] OtherFiles otherFiles)
        {
            if (id != otherFiles.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(otherFiles);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OtherFilesExists(otherFiles.Id))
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
            return View(otherFiles);
        }

        // GET: OtherFiles/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var otherFiles = await _context.OtherFiles
                .FirstOrDefaultAsync(m => m.Id == id);
            if (otherFiles == null)
            {
                return NotFound();
            }

            return View(otherFiles);
        }

        // POST: OtherFiles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var otherFiles = await _context.OtherFiles.FindAsync(id);
            if (otherFiles != null)
            {
                _context.OtherFiles.Remove(otherFiles);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OtherFilesExists(long id)
        {
            return _context.OtherFiles.Any(e => e.Id == id);
        }
    }
}
