using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Project.Controllers
{
    public class OrderItemsController : Controller
    {
        private readonly StoreContext _context;

        public OrderItemsController(StoreContext context)
        {
            _context = context;
        }
        // GET: OrderItems
        public async Task<IActionResult> Index()
        {
            var storeContext = _context.OrderItems.Include(o => o.Order).Include(o => o.Product);
            return View(await storeContext.ToListAsync());
        }
        // GET: OrderItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var orderItem = await _context.OrderItems.Include(o => o.Order).Include(o => o.Product).FirstOrDefaultAsync(m => m.OrderItemId == id);
            if (orderItem == null)
            {
                return NotFound();
            }
            return View(orderItem);
        }
        // GET: OrderItems/Create
        public async Task<IActionResult> Create(int? orderId)
        {
            if (orderId == null)
            {
                return BadRequest();
            }
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
            {
                return NotFound();
            }
            var products = await _context.Products.Where(p => p.IsAvailable).ToListAsync();
            ViewData["OrderId"] = new SelectList(new[] { order }, "OrderId", "OrderId");
            ViewData["ProductId"] = new SelectList(products, "ProductId", "Name");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderId,ProductId,Quantity")] OrderItem orderItem, string submitAction)
        {
            if (orderItem.Quantity <= 0)
            {
                ModelState.AddModelError("Quantity", "Quantity must be greater than 0");
            }
            var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == orderItem.ProductId);
            if (product == null)
            {
                ModelState.AddModelError("ProductId", "Product not found");
            }
            else
            {
                if (orderItem.Quantity > product.InStock)
                {
                    ModelState.AddModelError("Quantity", $"Cannot order more than {product.InStock} units of this product.");
                }
                orderItem.Price = product.Price * orderItem.Quantity;
            }
            if (!ModelState.IsValid)
            {
                var order = await _context.Orders.FindAsync(orderItem.OrderId);
                ViewData["OrderId"] = new SelectList(new[] { order }, "OrderId", "OrderId");
                ViewData["ProductId"] = new SelectList(await _context.Products.Where(p => p.IsAvailable).ToListAsync(), "ProductId", "Name");
                return View(orderItem);
            }
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.OrderItems.Add(orderItem);
                product.InStock -= orderItem.Quantity;
                product.IsAvailable = product.InStock > 0;
                _context.Update(product);
                await _context.SaveChangesAsync();
                var order = await _context.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.OrderId == orderItem.OrderId);
                if (order != null)
                {
                    order.TotalAmount = order.OrderItems.Sum(oi => oi.Price);
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                if (submitAction == "Pay" && order != null)
                {
                    var payment = new Payment
                    {
                        OrderId = order.OrderId,
                        Amount = order.TotalAmount,
                        PaymentDate = DateTime.Now,
                        Method = "Not selected", 
                        Status = "In process"
                    };
                    _context.Payments.Add(payment);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                    return RedirectToAction("Details", "Payments", new { id = payment.PaymentId });
                }
                await transaction.CommitAsync();
                if (submitAction == "AddAnother")
                {
                    return RedirectToAction("Create", new { orderId = orderItem.OrderId });
                }
                return RedirectToAction("Details", "Orders", new { id = orderItem.OrderId });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", $"Error: {ex.Message}");
                return View(orderItem);
            }
        }
        // GET: OrderItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var orderItem = await _context.OrderItems.Include(oi => oi.Product).Include(oi => oi.Order).FirstOrDefaultAsync(oi => oi.OrderItemId == id);
            if (orderItem == null)
            {
                return NotFound();
            }
            ViewData["OrderId"] = new SelectList(_context.Orders, "OrderId", "OrderId", orderItem.OrderId);
            ViewData["ProductId"] = new SelectList(_context.Products.Select(p => new { p.ProductId, p.Name }), "ProductId","Name",orderItem.ProductId);
            return View(orderItem);
        }
        // POST: OrderItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OrderItemId,Quantity")] OrderItem orderItem)
        {
            if (id != orderItem.OrderItemId)
            {
                return NotFound();
            }
            var existingItem = await _context.OrderItems.Include(oi => oi.Order).FirstOrDefaultAsync(oi => oi.OrderItemId == id);
            if (existingItem == null)
            {
                return NotFound();
            }
            var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == existingItem.ProductId);
            if (product == null)
            {
                return NotFound();
            }
            if (orderItem.Quantity <= 0)
            {
                ModelState.AddModelError("Quantity", "Quantity must be greater than 0.");
            }
            else if (orderItem.Quantity > product.InStock + existingItem.Quantity)
            {
                ModelState.AddModelError("Quantity", $"Cannot exceed available stock ({product.InStock + existingItem.Quantity}).");
            }
            if (!ModelState.IsValid)
            {
                return View(existingItem);
            }
            int quantityChange = orderItem.Quantity - existingItem.Quantity;
            product.InStock -= quantityChange;
            existingItem.Quantity = orderItem.Quantity;
            existingItem.Price = product.Price * orderItem.Quantity;
            existingItem.Order.TotalAmount = existingItem.Order.OrderItems.Sum(oi => oi.Price);
            try
            {
                _context.Update(product);
                _context.Update(existingItem);
                _context.Update(existingItem.Order);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderItemExists(orderItem.OrderItemId))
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
        // GET: OrderItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var orderItem = await _context.OrderItems.Include(o => o.Order).Include(o => o.Product).FirstOrDefaultAsync(m => m.OrderItemId == id);
            if (orderItem == null)
            {
                return NotFound();
            }
            return View(orderItem);
        }
        // POST: OrderItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var orderItem = await _context.OrderItems.FindAsync(id);
            if (orderItem == null)
            {
                return NotFound();
            }
            bool itemUsed = await _context.Orders.Include(o => o.OrderItems).AnyAsync(o => o.OrderItems.Any(oi => oi.OrderItemId == id));
            if (itemUsed)
            {
                ModelState.AddModelError("", "Cannot delete this order item as it is associated with existing orders.");
                return View("Delete", orderItem);
            }
            _context.OrderItems.Remove(orderItem);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        private bool OrderItemExists(int id)
        {
            return _context.OrderItems.Any(e => e.OrderItemId == id);
        }
    }
}
