using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Project.Controllers
{
    public class AdminsController : Controller
    {
        private readonly StoreContext _context;

        public AdminsController(StoreContext context)
        {
            _context = context;
        }

        // GET: Admins
        public async Task<IActionResult> Index()
        {
            return View();
        }
        public async Task<IActionResult> IndexAdmin()
        {
            var admins = await _context.Admin.ToListAsync();
            return View(admins);
        }

        // GET: Admins/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var admin = await _context.Admin.FirstOrDefaultAsync(m => m.UserId == id);
            if (admin == null)
            {
                return NotFound();
            }
            return View(admin);
        }
        // GET: Admins/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: Admins/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RoleAdmin,Name,Email,Password,PhoneNumber")] Admin admin)
        {
            ModelState.Remove("Role");
            admin.Role = "Admin";
            if (ModelState.IsValid)
            {
                var duplicate = _context.Users.Any(u => u.Name == admin.Name || u.Email == admin.Email ||  u.PhoneNumber == admin.PhoneNumber);
                if (duplicate)
                {
                    ModelState.AddModelError("", "User with the same Name, Email, or Phone Number already exists.");
                    return View(admin);
                }
                _context.Add(admin);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(admin);
        }
        // GET: Admins/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var admin = await _context.Admin.FindAsync(id);
            if (admin == null)
            {
                return NotFound();
            }
            return View(admin);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RoleAdmin,UserId,Name,Email,Password,PhoneNumber")] Admin admin)
        {
            ModelState.Remove("Role");
            if (id != admin.UserId)
            {
                return NotFound();
            }
            admin.Role = "Admin";
            if (ModelState.IsValid)
            {
                var duplicate = _context.Users.Any(u => u.UserId != admin.UserId && (u.Name == admin.Name || u.Email == admin.Email || u.PhoneNumber == admin.PhoneNumber));
                if (duplicate)
                {
                    ModelState.AddModelError("", "Another user with the same Name, Email, or Phone Number already exists.");
                    return View(admin);
                }
                try
                {
                    _context.Update(admin);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdminExists(admin.UserId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(admin);
        }
        // GET: Admins/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var admin = await _context.Admin.FirstOrDefaultAsync(m => m.UserId == id);
            if (admin == null)
            {
                return NotFound();
            }

            return View(admin);
        }
        // POST: Admins/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var admin = await _context.Admin.FindAsync(id);
            if (admin != null)
            {
                _context.Admin.Remove(admin);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        private bool AdminExists(int id)
        {
            return _context.Admin.Any(e => e.UserId == id);
        }
    }
}
