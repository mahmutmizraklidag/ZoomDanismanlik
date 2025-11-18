using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ZoomDanismanlik.Data;
using ZoomDanismanlik.Entities;

namespace ZoomDanismanlik.Areas.admin.Controllers
{
    [Area("admin")]
    public class ContactFormsController : Controller
    {
        private readonly DatabaseContext _context;

        public ContactFormsController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: admin/ContactForms
        public async Task<IActionResult> Index()
        {
            return View(await _context.ContactForm.ToListAsync());
        }

        // GET: admin/ContactForms/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contactForm = await _context.ContactForm
                .FirstOrDefaultAsync(m => m.Id == id);
            if (contactForm == null)
            {
                return NotFound();
            }

            return View(contactForm);
        }

        // GET: admin/ContactForms/Create
      
        // GET: admin/ContactForms/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contactForm = await _context.ContactForm
                .FirstOrDefaultAsync(m => m.Id == id);
            if (contactForm == null)
            {
                return NotFound();
            }

            return View(contactForm);
        }

        // POST: admin/ContactForms/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contactForm = await _context.ContactForm.FindAsync(id);
            if (contactForm != null)
            {
                _context.ContactForm.Remove(contactForm);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ContactFormExists(int id)
        {
            return _context.ContactForm.Any(e => e.Id == id);
        }
    }
}
