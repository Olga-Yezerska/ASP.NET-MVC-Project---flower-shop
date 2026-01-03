using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.ProjectModel;
using Newtonsoft.Json;
using Project.Models;
using Microsoft.EntityFrameworkCore;
public class CartController : Controller
{
    private readonly StoreContext _context;
    public CartController(StoreContext context)
    {
        _context = context;
    }
    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null || !product.IsAvailable)
        {
            return NotFound();
        }
        var cart = GetCart();
        var existing = cart.FirstOrDefault(c => c.ProductId == productId);
        if (existing != null)
        {
            existing.Quantity++;
        }
        else
        {
            cart.Add(new OrderItem
            {
                ProductId = product.ProductId,
                Quantity = 1,
                Price = product.Price
            });
        }
        SaveCart(cart);
        return RedirectToAction("Catalog", "Products");
    }
    public IActionResult Index()
    {
        var cart = GetCart();
        return View(cart);
    }
    public IActionResult Remove(int productId)
    {
        var cart = GetCart();
        cart.RemoveAll(c => c.ProductId == productId);
        SaveCart(cart);
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout()
    {
        var username = HttpContext.Session.GetString("Username");
        if (string.IsNullOrEmpty(username))
        {
            return RedirectToAction("Login", "Users");
        }
        var client = await _context.Users.OfType<Client>().FirstOrDefaultAsync(u => u.Name == username);
        if (client == null)
        {
            return RedirectToAction("Login", "Users");
        }
        var cart = GetCart(); 
        if (!cart.Any())
        {
            TempData["Error"] = "Your cart is empty!";
            return RedirectToAction(nameof(Index));
        }
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var order = new Order
            {
                ClientId = client.UserId,
                Address = client.Address,
                OrderDate = DateTime.Now,
                TotalAmount = cart.Sum(i => i.Price * i.Quantity),
                Status = "Processing"
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync(); 
            foreach (var item in cart)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product == null)
                {
                    throw new InvalidOperationException($"Product with ID {item.ProductId} not found.");
                }
                if (item.Quantity > product.InStock)
                {
                    ModelState.AddModelError("", $"Not enough stock for {product.Name}. Available: {product.InStock}");
                    await transaction.RollbackAsync();
                    return View("Index", cart);
                }
                if (order.OrderId.HasValue) 
                { 
                    item.OrderId = order.OrderId.Value; 
                } 
                else 
                { 
                    throw new InvalidOperationException("Order ID is not set."); 
                }
                _context.OrderItems.Add(item);
                product.InStock -= item.Quantity;
                product.IsAvailable = product.InStock > 0;
                _context.Products.Update(product);
            }
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            SaveCart(new List<OrderItem>());
            return RedirectToAction("ChoosePayment", "Cart", new { orderId = order.OrderId });
        }
        catch
        {
            await transaction.RollbackAsync();
            TempData["Error"] = "Something went wrong while processing your order.";
            return RedirectToAction(nameof(Index));
        }
    }
    // GET: Cart/ChoosePayment
    public async Task<IActionResult> ChoosePayment(int orderId)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null)
        {
            return NotFound();
        }
        ViewBag.OrderId = orderId;
        return View();
    }
    // POST: Cart/ChoosePayment
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChoosePayment(int orderId, string method)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null)
        {
            return NotFound();
        }
        var payment = new Payment
        {
            OrderId = order.OrderId,
            Amount = order.TotalAmount,
            PaymentDate = DateTime.Now,
            Method = method,
            Status = "In process"
        };
        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();
        return RedirectToAction("Orders", "Clients", new { area = "" });
    }
    private List<OrderItem> GetCart()
    {
        var json = HttpContext.Session.GetString("Cart");
        return string.IsNullOrEmpty(json) ? new List<OrderItem>() : JsonConvert.DeserializeObject<List<OrderItem>>(json);
    }
    private void SaveCart(List<OrderItem> cart)
    {
        HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));
    }
}
