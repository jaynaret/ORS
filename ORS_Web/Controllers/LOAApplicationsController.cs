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
    public class LOAApplicationsController : Controller
    {
        private readonly ORS_WebContext _context;

        public LOAApplicationsController(ORS_WebContext context)
        {
            _context = context;
        }

        // GET: LOAApplications
        public async Task<IActionResult> Index()
        {
            return View(await _context.LOAApplication.ToListAsync());
        }

        // GET: LOAApplications/Details/5
        [HttpGet("LOAApplications/Details/{transNum}")]
        public async Task<IActionResult> Details(string transNum)
        {
            if (transNum == null)
            {
                return NotFound();
            }

            var lOAApplication = await _context.LOAApplication
                .OrderByDescending(m => m.Id)
                .FirstOrDefaultAsync(m => m.TransNum == transNum);
            if (lOAApplication == null)
            {
                return NotFound();
            }

            return View(lOAApplication);
        }

        [HttpGet("LOAApplications/FileLinks/{transNum}")]
        public async Task<IActionResult> FileLinks(string transNum)
        {
            if (transNum == null)
            {
                return NotFound();
            }

            var lOAApplication = await _context.LOAApplication
                .OrderByDescending(m => m.Id)
                .FirstOrDefaultAsync(m => m.TransNum == transNum);
            if (lOAApplication == null)
            {
                return NotFound();
            }

            return Json(lOAApplication);
        }

        // GET: LOAApplications/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: LOAApplications/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TransNum,PEZAIncharge,FileLink,DateUploaded")] LOAApplication lOAApplication)
        {
            if (ModelState.IsValid)
            {
                _context.Add(lOAApplication);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(lOAApplication);
        }

        // GET: LOAApplications/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lOAApplication = await _context.LOAApplication.FindAsync(id);
            if (lOAApplication == null)
            {
                return NotFound();
            }
            return View(lOAApplication);
        }

        // POST: LOAApplications/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TransNum,PEZAIncharge,FileLink,DateUploaded")] LOAApplication lOAApplication)
        {
            if (id != lOAApplication.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lOAApplication);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LOAApplicationExists(lOAApplication.Id))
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
            return View(lOAApplication);
        }

        // GET: LOAApplications/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lOAApplication = await _context.LOAApplication
                .FirstOrDefaultAsync(m => m.Id == id);
            if (lOAApplication == null)
            {
                return NotFound();
            }

            return View(lOAApplication);
        }

        // POST: LOAApplications/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var lOAApplication = await _context.LOAApplication.FindAsync(id);
            if (lOAApplication != null)
            {
                _context.LOAApplication.Remove(lOAApplication);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LOAApplicationExists(int id)
        {
            return _context.LOAApplication.Any(e => e.Id == id);
        }
    }
}
