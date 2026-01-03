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
    public class DeliveriesController : Controller
    {
        private readonly StoreContext _context;

        public DeliveriesController(StoreContext context)
        {
            _context = context;
        }

        // GET: Deliveries
        public async Task<IActionResult> Index()
        {
            return View(await _context.Deliveries.ToListAsync());
        }

        // GET: Deliveries/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var delivery = await _context.Deliveries.FirstOrDefaultAsync(m => m.DeliveryId == id);
            if (delivery == null)
            {
                return NotFound();
            }
            return View(delivery);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        // POST: Deliveries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Status,OrderId,CourierId")] Delivery delivery)
        {
            ModelState.Remove("DeliveryDate");
            ModelState.Remove("Address");
            ModelState.Remove("Order");
            var order = await _context.Orders.FindAsync(delivery.OrderId);
            if (order == null)
            {
                ModelState.AddModelError("OrderId", "The selected order does not exist.");
                return View(delivery);
            }
            bool deliveryExists = await _context.Deliveries.AnyAsync(d => d.OrderId == delivery.OrderId);
            if (deliveryExists)
            {
                ModelState.AddModelError("OrderId", "Delivery for this order already exists.");
                return View(delivery);
            }
            delivery.DeliveryDate = DateTime.Now;
            delivery.Address = order.Address;
            delivery.Status = string.IsNullOrWhiteSpace(order.Status) ? "Is delivering" : delivery.Status;
            var curier = await _context.Users.OfType<Courier>().FirstOrDefaultAsync(u => u.UserId == delivery.CourierId);
            if (curier == null)
            {
                ModelState.AddModelError("CourierId", "The selected courier does not exist.");
                return View(delivery);
            }
            if (!ModelState.IsValid)
            {
                return View(delivery);
            }
            _context.Add(delivery);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = delivery.DeliveryId });
        }

        // GET: Deliveries/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var delivery = await _context.Deliveries.FindAsync(id);
            if (delivery == null)
            {
                return NotFound();
            }
            bool canEdit = delivery.Status != "Delivered";
            ViewData["CanEdit"] = canEdit;
            if (!canEdit)
            {
                TempData["Error"] = "This delivery cannot be edited.";
            }
            return View(delivery);
        }

        // POST: Deliveries/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DeliveryId,Status,CourierId")] Delivery delivery)
        {
            if (id != delivery.DeliveryId)
            {
                return NotFound();
            }
            var existingDelivery = await _context.Deliveries.AsNoTracking().FirstOrDefaultAsync(d => d.DeliveryId == id);
            if (existingDelivery == null)
            {
                return NotFound();
            }
            bool canEdit = existingDelivery.Status != "Delivered";
            ViewData["CanEdit"] = canEdit;
            if (!canEdit)
            {
                ModelState.AddModelError("", "This delivery cannot be edited.");
                return View(existingDelivery);
            }
            var courier = await _context.Users.OfType<Courier>().FirstOrDefaultAsync(u => u.UserId == delivery.CourierId);
            if (courier == null)
            {
                ModelState.AddModelError("CourierId", "The selected courier does not exist.");
            }
            if (!ModelState.IsValid)
            {
                return View(existingDelivery);
            }
            try
            {
                existingDelivery.Status = delivery.Status;
                existingDelivery.CourierId = delivery.CourierId;

                _context.Update(existingDelivery);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!DeliveryExists(existingDelivery.DeliveryId))
                {
                    return NotFound();
                }
                else
                {
                    ModelState.AddModelError("", "An error occurred while updating the delivery. Please try again.");
                    return View(existingDelivery);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
                return View(existingDelivery);
            }
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var delivery = await _context.Deliveries.FirstOrDefaultAsync(m => m.DeliveryId == id);
            if (delivery == null)
            {
                return NotFound();
            }
            return View(delivery);
        }
        // POST: Deliveries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var delivery = await _context.Deliveries.FindAsync(id);
            if (delivery == null)
            {
                ModelState.AddModelError("", "Delivery not found.");
                return View("Delete");
            }
            if(delivery.DeliveryDate > DateTime.Now.AddYears(-1))
            {
                ModelState.AddModelError("", "Cannot delete deliveries made within the last year.");
                return View("Delete", delivery);
            }
            if(delivery.Status == "Is delivering")
            {
                ModelState.AddModelError("", "Cannot delete current delivery.");
                return View("Delete", delivery);
            }
            _context.Deliveries.Remove(delivery);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Track()
        {
            return View();
        }
        private bool DeliveryExists(int id)
        {
            return _context.Deliveries.Any(e => e.DeliveryId == id);
        }
    }
}
