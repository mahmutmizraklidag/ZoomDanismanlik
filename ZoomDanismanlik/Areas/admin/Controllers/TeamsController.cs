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
    [Area("admin"), Authorize]
    public class TeamsController : Controller
    {
        private readonly DatabaseContext _context;
        private readonly IMemoryCache _memoryCache;
        public TeamsController(DatabaseContext context, IMemoryCache memoryCache)
        {
            _context = context;
            _memoryCache = memoryCache;
        }

        // GET: admin/Teams
        public async Task<IActionResult> Index()
        {
            return View(await _context.Teams.ToListAsync());
        }

       
        // GET: admin/Teams/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: admin/Teams/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Team team,IFormFile? Image)
        {
            if (ModelState.IsValid)
            {
                if (Image is not null) team.Image = await FileHelper.FileLoaderAsync(Image);
                _context.Add(team);
                await _context.SaveChangesAsync();
                // 🔥 Cache temizleniyor
                _memoryCache.Remove("SiteData_Tr");
                _memoryCache.Remove("SiteData_En");
                return RedirectToAction(nameof(Index));
            }
            return View(team);
        }

        // GET: admin/Teams/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var team = await _context.Teams.FindAsync(id);
            if (team == null)
            {
                return NotFound();
            }
            return View(team);
        }

        // POST: admin/Teams/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Team team,IFormFile? Image)
        {
            if (id != team.Id)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(team);
            }
            var dbTeam=await _context.Teams.FindAsync(id);
            if (dbTeam is null) return NotFound();
            if (Image is not null)
            {
                if (!string.IsNullOrEmpty(dbTeam.Image))
                {
                    FileHelper.DeleteFile(dbTeam.Image);
                }
                dbTeam.Image = await FileHelper.FileLoaderAsync(Image);
            }
            dbTeam.Name = team.Name;
            dbTeam.Position = team.Position;
            dbTeam.IsHomePage = team.IsHomePage;
            dbTeam.Language = team.Language;
            await _context.SaveChangesAsync();
            // 🔥 Cache temizleniyor
            _memoryCache.Remove("SiteData_Tr");
            _memoryCache.Remove("SiteData_En");
            return RedirectToAction("Index", "Teams", new {area="admin"});
          
        }

        // GET: admin/Teams/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var team = await _context.Teams
                .FirstOrDefaultAsync(m => m.Id == id);
            if (team == null)
            {
                return NotFound();
            }

            return View(team);
        }

        // POST: admin/Teams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var team = await _context.Teams.FindAsync(id);
            if (team != null)
            {
                if (!string.IsNullOrEmpty(team.Image))
                {
                    FileHelper.DeleteFile(team.Image);
                }
                _context.Teams.Remove(team);
            }

            await _context.SaveChangesAsync();
            // 🔥 Cache temizleniyor
            _memoryCache.Remove("SiteData_Tr");
            _memoryCache.Remove("SiteData_En");
            return RedirectToAction(nameof(Index));
        }

        private bool TeamExists(int id)
        {
            return _context.Teams.Any(e => e.Id == id);
        }
    }
}
