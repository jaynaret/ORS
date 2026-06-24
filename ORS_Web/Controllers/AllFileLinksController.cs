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
    public class AllFileLinksController : Controller
    {
        private readonly ORS_WebContext _context;

        public AllFileLinksController(ORS_WebContext context)
        {
            _context = context;
        }

        // GET: AllFileLinks
        public async Task<IActionResult> Index()
        {
            var allFileLinks = await (
                from loa in _context.LOAApplication
                select new AllFileLinks
                {
                    Id = loa.Id,
                    FileLink = loa.FileLink,
                    Source = "LOAApplication"
                }
            )
            .Union(
                from cargo in _context.UploadFileCargo
                select new AllFileLinks
                {
                    Id = cargo.Id,
                    FileLink = cargo.FileLink,
                    Source = "UploadFileCargo"
                }
            )
            .Union(
                from cargo in _context.CargoLabel
                select new AllFileLinks
                {
                    Id = cargo.Id,
                    FileLink = cargo.FileLink,
                    Source = "CargoLabel"
                }
            )
            .Union(

                from checklist in _context.ChecklistUploads
                select new AllFileLinks
                {
                    Id = (int)checklist.Id,
                    FileLink = checklist.FileLink,
                    Source = "ChecklistUploads"
                }
            )
            .Union(
                from inv in _context.InvoicePacking
                select new AllFileLinks
                {
                    Id = inv.Id,
                    FileLink = inv.FileLink,
                    Source = "InvoicePacking"
                }
            )
            .ToListAsync();

            return View(allFileLinks);
        }

        // GET: AllFileLinks/Details/5
        [HttpGet("AllFileLinks/Details/{transNum}")]
        public async Task<IActionResult> Details(string transNum)
        {
            if (string.IsNullOrEmpty(transNum))
                return NotFound();

            var allFileLinks = await (
                from loa in _context.LOAApplication
                where loa.TransNum == transNum
                select new AllFileLinks
                {
                    Id = loa.Id,
                    FileLink = loa.FileLink,
                    Source = "LOAApplication"
                }
            )
            .Union(
                from cargo in _context.UploadFileCargo
                where cargo.TransNum == transNum
                select new AllFileLinks
                {
                    Id = cargo.Id,
                    FileLink = cargo.FileLink,
                    Source = "UploadFileCargo"
                }
            )
            .Union(
                from cargo in _context.CargoLabel
                where cargo.TransNum == transNum
                select new AllFileLinks
                {
                    Id = cargo.Id,
                    FileLink = cargo.FileLink,
                    Source = "CargoLabel"
                }
            )
            .Union(
                from inv in _context.InvoicePacking
                where inv.TransNum == transNum
                select new AllFileLinks
                {
                    Id = inv.Id,
                    FileLink = inv.FileLink,
                    Source = "InvoicePacking"
                }
            )
            .Union(
                from checklist in _context.ChecklistUploads
                where checklist.TransNum == transNum
                select new AllFileLinks
                {
                    Id = (int)checklist.Id,
                    FileLink = checklist.FileLink,
                    Source = "ChecklistUploads"
                }
            )
            .Union(
                from others in _context.OtherFiles
                where others.TransNum == transNum
                select new AllFileLinks
                {
                    Id = (int)others.Id, // assuming long → int fix is done in model
                    FileLink = others.FileLink,
                    Source = "OtherFiles"
                }
            )
            .ToListAsync();

            if (allFileLinks == null || !allFileLinks.Any())
                return NotFound();

            // ✅ Removed the GroupBy/First() filter
            // Now you’ll get all the “OtherFiles”, not just one

            var uploadsRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            var errorLogs = new List<string>();
            foreach (var file in allFileLinks)
            {
                try
                {
                    var actual_path = file.FileLink;
                    var fileName = Path.GetFileName(file.FileLink);
                    //var targetDir = Path.Combine(uploadsRoot, file.Source, transNum);
                    //if (!Directory.Exists(targetDir))
                    //    Directory.CreateDirectory(targetDir);

                    //var destPath = Path.Combine(targetDir, fileName);

                    //// Only copy if the UNC path exists
                    //if (System.IO.File.Exists(file.FileLink) && !System.IO.File.Exists(destPath))
                    //    System.IO.File.Copy(file.FileLink, destPath, true);

                    // ✅ Always rewrite the public path no matter what
                    file.FileLink = $"/uploads/{file.Source}/{transNum}/{fileName}";
                    file.ActualPath = actual_path;
                }
                catch (Exception ex)
                {
                    errorLogs.Add($"File {file.Source} ID {file.Id} failed: {ex.Message}");
                }
            }

            ViewBag.ErrorLogs = errorLogs;
            return View(allFileLinks);
        }

        // GET: AllFileLinks/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: AllFileLinks/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FileLink,Source")] AllFileLinks allFileLinks)
        {
            if (ModelState.IsValid)
            {
                _context.Add(allFileLinks);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(allFileLinks);
        }

        // GET: AllFileLinks/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var allFileLinks = await _context.AllFileLinks.FindAsync(id);
            if (allFileLinks == null)
            {
                return NotFound();
            }
            return View(allFileLinks);
        }

        // POST: AllFileLinks/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FileLink,Source")] AllFileLinks allFileLinks)
        {
            if (id != allFileLinks.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(allFileLinks);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AllFileLinksExists(allFileLinks.Id))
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
            return View(allFileLinks);
        }

        // GET: AllFileLinks/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var allFileLinks = await _context.AllFileLinks
                .FirstOrDefaultAsync(m => m.Id == id);
            if (allFileLinks == null)
            {
                return NotFound();
            }

            return View(allFileLinks);
        }

        // POST: AllFileLinks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var allFileLinks = await _context.AllFileLinks.FindAsync(id);
            if (allFileLinks != null)
            {
                _context.AllFileLinks.Remove(allFileLinks);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AllFileLinksExists(int id)
        {
            return _context.AllFileLinks.Any(e => e.Id == id);
        }
    }
}
