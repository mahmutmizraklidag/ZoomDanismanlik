using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ZoomDanismanlik.Data;
using ZoomDanismanlik.Entities;
using ZoomDanismanlik.Utils;

namespace ZoomDanismanlik.Areas.admin.Controllers
{
    [Area("admin"),Authorize]
    public class AboutsController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly IMemoryCache _memoryCache;
        public AboutsController(DatabaseContext context, IMemoryCache memoryCache)
        {
            _context = context;
            _memoryCache = memoryCache;
        }

        // GET: admin/Abouts
        public async Task<IActionResult> Index()
        {
            return View(await _context.Abouts.ToListAsync());
        }

     
        // GET: admin/Abouts/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: admin/Abouts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(About about, IFormFile? Image, IFormFile? HomeImage)
        {
            if (ModelState.IsValid)
            {
                if (Image is not null) about.Image = await FileHelper.FileLoaderAsync(Image);
                if (HomeImage is not null) about.HomeImage = await FileHelper.FileLoaderAsync(HomeImage);
                _context.Add(about);
                await _context.SaveChangesAsync();
                // 🔥 Cache temizleniyor
                _memoryCache.Remove("SiteData_Tr");
                _memoryCache.Remove("SiteData_En");
                return RedirectToAction(nameof(Index));
            }
            return View(about);
        }

        // GET: admin/Abouts/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var about = await _context.Abouts.FindAsync(id);
            if (about == null)
            {
                return NotFound();
            }
            return View(about);
        }

        // POST: admin/Abouts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,About about, IFormFile? Image, IFormFile? HomeImage)
        {
            if (id != about.Id)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
                return View(about);

            var dbAbout = await _context.Abouts.FindAsync(id);
            if (dbAbout == null) return NotFound();

            dbAbout.Title = about.Title;
            dbAbout.Description = about.Description;
            dbAbout.HomeTitle = about.HomeTitle;
            dbAbout.HomeDescription = about.HomeDescription;
            dbAbout.Keywords = about.Keywords;
            dbAbout.MetaDescription = about.MetaDescription;
            dbAbout.MetaTitle = about.MetaTitle;
            dbAbout.Language = about.Language;
            if (Image is not null)
            {
                if (!string.IsNullOrEmpty(dbAbout.Image))
                {
                    FileHelper.DeleteFile(dbAbout.Image);
                }
                dbAbout.Image = await FileHelper.FileLoaderAsync(Image);
            }
            if (HomeImage is not null)
            {
                if (!string.IsNullOrEmpty(dbAbout.HomeImage))
                {
                    FileHelper.DeleteFile(dbAbout.HomeImage);
                }
                dbAbout.HomeImage = await FileHelper.FileLoaderAsync(HomeImage);
            }
            await _context.SaveChangesAsync();
            // 🔥 Cache temizleniyor
            _memoryCache.Remove("SiteData_Tr");
            _memoryCache.Remove("SiteData_En");
            return RedirectToAction("Index", "Abouts", new { area = "Admin" });
        }

        // GET: admin/Abouts/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var about = await _context.Abouts
                .FirstOrDefaultAsync(m => m.Id == id);
            if (about == null)
            {
                return NotFound();
            }

            return View(about);
        }

        // POST: admin/Abouts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var about = await _context.Abouts.FindAsync(id);
            if (about != null)
            {
                if (!string.IsNullOrEmpty(about.Image))
                {
                    FileHelper.DeleteFile(about.Image);
                }
                if (!string.IsNullOrEmpty(about.HomeImage))
                {
                    FileHelper.DeleteFile(about.HomeImage);
                }
                _context.Abouts.Remove(about);
            }

            await _context.SaveChangesAsync();
            // 🔥 Cache temizleniyor
            _memoryCache.Remove("SiteData_Tr");
            _memoryCache.Remove("SiteData_En");
            return RedirectToAction(nameof(Index));
        }

        private bool AboutExists(int id)
        {
            return _context.Abouts.Any(e => e.Id == id);
        }
    }
}
