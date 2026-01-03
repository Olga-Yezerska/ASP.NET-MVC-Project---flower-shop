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
    public class PaymentsController : Controller
    {
        private readonly StoreContext _context;

        public PaymentsController(StoreContext context)
        {
            _context = context;
        }

        // GET: Payments
        public async Task<IActionResult> Index()
        {
            return View(await _context.Payments.ToListAsync());
        }

        // GET: Payments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var payment = await _context.Payments.FirstOrDefaultAsync(m => m.PaymentId == id);
            if (payment == null)
            {
                return NotFound();
            }
            return View(payment);
        }
        // GET: Payments/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: Payments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PaymentId,Method,Status,OrderId")] Payment payment)
        {
            ModelState.Remove("Amount");
            ModelState.Remove("PaymentDate");
            ModelState.Remove("Order");
            var order = await _context.Orders.FindAsync(payment.OrderId);
            if (order == null)
            {
                ModelState.AddModelError("OrderId", "The selected order does not exist.");
                return View(payment);
            }
            payment.Amount = order.TotalAmount;
            payment.PaymentDate = DateTime.Now;
            payment.Status = string.IsNullOrWhiteSpace(payment.Status) ? "In process" : payment.Status;
            if (!ModelState.IsValid)
            {
                return View(payment);
            }
            _context.Add(payment);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = payment.PaymentId });
        }
        // GET: Payments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null)
            {
                return NotFound();
            }
            bool canEdit = payment.Status != "Completed";
            ViewData["CanEdit"] = canEdit;
            if (!canEdit)
            {
                TempData["Error"] = "This payment cannot be edited.";
            }
            return View(payment);
        }

        // POST: Payments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PaymentId,Method,Status")] Payment payment)
        {
            if (id != payment.PaymentId)
            {
                return NotFound();
            }
            ModelState.Remove("Order");
            var existingPayment = await _context.Payments.AsNoTracking().FirstOrDefaultAsync(p => p.PaymentId == id);
            if (existingPayment == null)
            {
                return NotFound();
            }
            bool canEdit = existingPayment.Status != "Completed";
            ViewData["CanEdit"] = canEdit;
            if (!canEdit)
            {
                ModelState.AddModelError("", "This payment cannot be edited.");
                return View(existingPayment);
            }
            if (!ModelState.IsValid)
            {
                return View(existingPayment);
            }
            try
            {
                existingPayment.Status = payment.Status;
                existingPayment.Method = payment.Method;

                _context.Update(existingPayment);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!PaymentExists(existingPayment.PaymentId))
                {
                    return NotFound();
                }
                else
                {
                    ModelState.AddModelError("", "An error occurred while updating the payment. Please try again.");
                    return View(existingPayment);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An unexpected error occurred. Please try again.");
                return View(existingPayment);
            }
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var payment = await _context.Payments.FirstOrDefaultAsync(m => m.PaymentId == id);
            if (payment == null)
            {
                return NotFound();
            }
            return View(payment);
        }
        // POST: Payments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payment = await _context.Payments.FindAsync(id);

            if (payment == null)
            {
                ModelState.AddModelError("", "Payment not found.");
                return View("Delete");
            }
            if (payment.Status == "In process")
            {
                ModelState.AddModelError("", "This payment cannot be deleted.");
                return View("Delete", payment);
            }
            if(payment.PaymentDate > DateTime.Now.AddYears(-1))
            {
                ModelState.AddModelError("", "Payments made within the last year cannot be deleted.");
                return View("Delete", payment);
            }
            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        private bool PaymentExists(int id)
        {
            return _context.Payments.Any(e => e.PaymentId == id);
        }
    }
}
