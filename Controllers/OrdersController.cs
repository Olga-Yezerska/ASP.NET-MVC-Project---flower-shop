using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Models;
namespace Project.Controllers
{
    public class OrdersController : Controller
    {
        private readonly StoreContext _context;

        public OrdersController(StoreContext context)
        {
            _context = context;
        }
        // GET: Orders
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders.ToListAsync();
            return View(orders);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClientId,Status")] Order order)
        {
            ModelState.Remove("OrderDate");
            ModelState.Remove("Address");
            ModelState.Remove("TotalAmount");
            ModelState.Remove("Client");
            ModelState.Remove("Payment");
            ModelState.Remove("Delivery");
            ModelState.Remove("OrderItems");
            var client = await _context.Users.OfType<Client>().FirstOrDefaultAsync(u => u.UserId == order.ClientId);
            if (client == null)
            {
                ModelState.AddModelError("ClientId", "The selected client does not exist.");
                return View(order);
            }
            order.Address = client.Address;
            order.OrderDate = DateTime.Now;
            order.TotalAmount = 0m;
            order.Status = string.IsNullOrWhiteSpace(order.Status) ? "Processing" : order.Status;
            if (!ModelState.IsValid)
            {
                return View(order);
            }
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return RedirectToAction("Create", "OrderItems", new { orderId = order.OrderId });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", $"Failed to create order: {ex.Message}");
                return View(order);
            }
        }

        // GET: Orders/Details/
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var order = await _context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).Include(o => o.Client).FirstOrDefaultAsync(o => o.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }
        // GET: Orders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var order = await _context.Orders.Include(o => o.Client).FirstOrDefaultAsync(o => o.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }
        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int OrderId)  
        {
            var order = await _context.Orders.Include(o => o.OrderItems).Include(o => o.Payment).Include(o => o.Delivery).FirstOrDefaultAsync(o => o.OrderId == OrderId);
            if (order == null)
            {
                ModelState.AddModelError("", "Order not found.");
                return View("Delete"); 
            }
            if (order.OrderDate > DateTime.Now.AddYears(-1))
            {
                ModelState.AddModelError("", "Cannot delete an order created less than a year ago.");
                return View("Delete", order);
            }
            if (order.Status == "Completed" || order.Status == "Cancelled")
            {
                ModelState.AddModelError("", "Cannot delete a completed or canceled order.");
                return View("Delete", order);
            }
            if (order.OrderItems.Any() || order.Payment != null || order.Delivery != null)
            {
                ModelState.AddModelError("", "Cannot delete order that has related records.");
                return View("Delete", order);
            }
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var order = await _context.Orders.Include(o => o.Client).FirstOrDefaultAsync(o => o.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }
            bool canEdit = !(order.Status == "Completed" || order.Status == "Cancelled" ||
            order.OrderDate < DateTime.Now.AddYears(-1) ||
            await _context.Payments.AnyAsync(p => p.OrderId == order.OrderId && p.Status == "Completed"));
            ViewData["CanEdit"] = canEdit;
            if (!canEdit)
            {
                TempData["Error"] = "This order cannot be edited.";
            }
            return View(order);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OrderId,Address,Status")] Order order)
        {
            var existingOrder = await _context.Orders.FindAsync(id);
            if (existingOrder == null)
            {
                return NotFound();
            }
            bool canEdit = !(existingOrder.Status == "Completed" || existingOrder.Status == "Cancelled" || existingOrder.OrderDate < DateTime.Now.AddYears(-1) || await _context.Payments.AnyAsync(p => p.OrderId == id && p.Status == "Completed"));
            ViewData["CanEdit"] = canEdit;
            if (!canEdit)
            {
                ModelState.AddModelError("", "This order cannot be edited.");
                return View(existingOrder);
            }
            bool addressChanged = existingOrder.Address != order.Address;
            existingOrder.Address = order.Address;
            existingOrder.Status = order.Status;
            try
            {
                _context.Update(existingOrder);
                if (addressChanged)
                {
                    var deliveries = await _context.Deliveries.Where(d => d.OrderId == id).ToListAsync();
                    foreach (var delivery in deliveries)
                    {
                        delivery.Address = order.Address;
                        _context.Update(delivery);
                    }
                }
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", new { id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Update error: {ex.Message}");
                return View(existingOrder);
            }
        }
    }
}
