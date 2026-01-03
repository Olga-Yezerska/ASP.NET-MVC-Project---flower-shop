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
    public class CouriersController : Controller
    {
        private readonly StoreContext _context;

        public CouriersController(StoreContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> IndexCourier()
        {
            var couriers = await _context.Courier.ToListAsync();
            return View(couriers);
        }
        public async Task<IActionResult> Deliveries()
        {
            var Username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(Username))
            {
                return RedirectToAction("Login", "Users");
            }
            var courier = await _context.Users.OfType<Courier>().FirstOrDefaultAsync(c => c.Name == Username); 
            if (courier == null)
            {
                return NotFound();
            }
            var deliveries = await _context.Deliveries.Where(d => d.CourierId == courier.UserId).ToListAsync();
            return View(deliveries);
        }
        // GET: Couriers/EditDelivery/5
        public async Task<IActionResult> EditDelivery(int id)
        {
            var delivery = await _context.Deliveries.FindAsync(id);
            if (delivery == null)
            {
                return NotFound();
            }
            if (delivery.Status == "Delivered")
            {
                TempData["Error"] = "You cannot edit a completed delivery.";
                return RedirectToAction(nameof(Deliveries));
            }
            return View(delivery);
        }
        // POST: Couriers/EditDelivery/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDelivery(int id, [Bind("DeliveryId,Status")] Delivery delivery)
        {
            if (id != delivery.DeliveryId)
            {
                return NotFound();
            }
            var existingDelivery = await _context.Deliveries.FindAsync(id);
            if (existingDelivery == null)
            {
                return NotFound();
            }
            existingDelivery.Status = delivery.Status;
            try
            {
                _context.Update(existingDelivery);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Delivery status updated successfully.";
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["Error"] = "Error updating delivery. Try again later.";
            }
            return RedirectToAction(nameof(Deliveries));
        }
        // GET: Couriers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var courier = await _context.Courier.FirstOrDefaultAsync(m => m.UserId == id);
            if (courier == null)
            {
                return NotFound();
            }
            return View(courier);
        }

        // GET: Couriers/Create
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Transport,Status,UserId,Name,Email,Password,PhoneNumber")] Courier courier)
        {
            ModelState.Remove("Role");
            courier.Role = "Courier";
            if (ModelState.IsValid)
            {
                var duplicate = _context.Users.Any(u => u.Name == courier.Name || u.Email == courier.Email || u.PhoneNumber == courier.PhoneNumber);
                if (duplicate)
                {
                    ModelState.AddModelError("", "User with the same Name, Email, or Phone Number already exists.");
                    return View(courier);
                }
                _context.Add(courier);
                await _context.SaveChangesAsync();
                var admins = await _context.Admin.ToListAsync();
                return View("~/Views/Admins/Index.cshtml", admins);
            }
            return View(courier);
        }
        // GET: Couriers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var courier = await _context.Courier.FindAsync(id);
            if (courier == null)
            {
                return NotFound();
            }
            return View(courier);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Transport,Status,UserId,Name,Email,Password,PhoneNumber")] Courier courier)
        {
            ModelState.Remove("Role");
            if (id != courier.UserId)
            {
                return NotFound();
            }
            courier.Role = "Courier";
            if (ModelState.IsValid)
            {
                var duplicate = _context.Users.Any(u => u.UserId != courier.UserId && (u.Name == courier.Name || u.Email == courier.Email || u.PhoneNumber == courier.PhoneNumber));
                if (duplicate)
                {
                    ModelState.AddModelError("", "Another user with the same Name, Email, or Phone Number already exists.");
                    return View(courier);
                }
                try
                {
                    _context.Update(courier);
                    await _context.SaveChangesAsync();
                    var admins = await _context.Admin.ToListAsync();
                    return View("~/Views/Admins/Index.cshtml", admins);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CourierExists(courier.UserId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            return View(courier);
        }
        // GET: Couriers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var courier = await _context.Courier.FirstOrDefaultAsync(m => m.UserId == id);
            if (courier == null)
            {
                return NotFound();
            }
            return View(courier);
        }
        // POST: Couriers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var courier = await _context.Courier.FindAsync(id);
            if (courier == null)
            {
                return NotFound();
            }
            var hasDeliveries = await _context.Deliveries.AnyAsync(d => d.CourierId == id);
            if (hasDeliveries)
            {
                ModelState.AddModelError("", $"Cannot delete courier '{courier.Name}' because there are deliveries assigned.");
                return View(courier); 
            }
            _context.Courier.Remove(courier);
            await _context.SaveChangesAsync();
            var admins = await _context.Admin.ToListAsync();
            return View("~/Views/Admins/Index.cshtml", admins);
        }
        private bool CourierExists(int id)
        {
            return _context.Courier.Any(e => e.UserId == id);
        }
    }
}
