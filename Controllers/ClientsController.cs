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
    public class ClientsController : Controller
    {
        private readonly StoreContext _context;

        public ClientsController(StoreContext context)
        {
            _context = context;
        }
        // GET: Clients/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var client = await _context.Client.FirstOrDefaultAsync(m => m.UserId == id);
            if (client == null)
            {
                return NotFound();
            }
            return View(client);
        }

        // GET: Clients/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: Clients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Address,UserId,Name,Email,Password,PhoneNumber")] Client client)
        {
            if (ModelState.IsValid)
            {
                
                _context.Add(client);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(client);
        }
        // GET: Clients/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var client = await _context.Client.FindAsync(id);
            if (client == null)
            {
                return NotFound();
            }
            return View(client);
        }
        // POST: Clients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Client client)
        {
            ModelState.Remove("Password");
            ModelState.Remove("Role");
            if (id != client.UserId)
            {
                return NotFound();
            }
            var existing = await _context.Client.AsNoTracking().FirstOrDefaultAsync(c => c.UserId == id);
            if (existing == null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(client);
            }
            if (client.Email != existing.Email && await _context.Client.AnyAsync(c => c.Email == client.Email))
            {
                ModelState.AddModelError("Email", "This email already exists.");
            }
            if (client.PhoneNumber != existing.PhoneNumber && await _context.Client.AnyAsync(c => c.PhoneNumber == client.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "This phone number already exists.");
            }
            if (client.Name != existing.Name && await _context.Client.AnyAsync(c => c.Name == client.Name))
            {
                ModelState.AddModelError("Name", "This name already exists.");
            }
            if (!ModelState.IsValid)
            {
                return View(client);
            }
            try
            {
                client.Role = existing.Role;
                client.Password = existing.Password;
                _context.Update(client);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                {
                    ModelState.AddModelError(string.Empty, "Error: A client with this email, name, or phone already exists.");
                    return View(client);
                }
                throw; 
            }
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var client = await _context.Client.FirstOrDefaultAsync(m => m.UserId == id);
            if (client == null)
            {
                return NotFound();
            }
            return View(client);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var client = await _context.Client.FindAsync(id);
            if (client == null)
            {
                return NotFound();
            }
            bool hasOrders = await _context.Orders.AnyAsync(o => o.ClientId == id);
            if (hasOrders)
            {
                ModelState.AddModelError("", "Cannot delete this client because there are existing orders associated with them.");
                return View("Delete", client);
            }
            try
            {
                _context.Client.Remove(client);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx && (sqlEx.Number == 547)) 
                {
                    ModelState.AddModelError("", "Cannot delete this client because it is linked to other records.");
                    return View("Delete", client);
                }
                throw;
            }
        }
        public IActionResult Profile()
        {
            return View();
        }
        public IActionResult Index()
        {
            return View(_context.Client.ToList());
        }
        public async Task<IActionResult> Orders()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Users");
            }
            var client = await _context.Users.OfType<Client>().FirstOrDefaultAsync(c => c.Name == username);
            if (client == null)
            {
                return NotFound();
            }
            var orders = await _context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).Where(o => o.ClientId == client.UserId).OrderByDescending(o => o.OrderDate).ToListAsync();
            return View(orders);
        }
        public async Task<IActionResult> Deliveries()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Users");
            }
            var client = await _context.Users.OfType<Client>().FirstOrDefaultAsync(c => c.Name == username);
            if (client == null)
            {
                return NotFound();
            }
            var deliveries = await _context.Deliveries.Where(d => _context.Orders.Any(o => o.OrderId == d.OrderId && o.ClientId == client.UserId)).OrderByDescending(d => d.DeliveryDate).ToListAsync();
            return View(deliveries);
        }
        // GET: Clients/Reviews
        public async Task<IActionResult> Reviews()
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Users");
            }
            var client = await _context.Users.OfType<Client>().FirstOrDefaultAsync(c => c.Name == username);
            if (client == null)
            {
                return NotFound();
            }
            var reviews = await _context.Review.Where(r => r.ClientId == client.UserId).OrderByDescending(r => r.ReviewId).ToListAsync();
            return View(reviews);
        }
        // POST: Clients/AddReview
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(int rating, string comment)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login", "Users");
            }
            var client = await _context.Users.OfType<Client>().FirstOrDefaultAsync(c => c.Name == username);
            if (client == null)
            {
                return NotFound();
            }
            if (rating < 1 || rating > 5)
            {
                ModelState.AddModelError("Rating", "Rating must be between 1 and 5.");
                var existingReviews = await _context.Review.Where(r => r.ClientId == client.UserId).OrderByDescending(r => r.ReviewId).ToListAsync();
                return View("Reviews", existingReviews);
            }
            if (string.IsNullOrWhiteSpace(comment))
            {
                ModelState.AddModelError("Comment", "Comment cannot be empty.");
                var existingReviews = await _context.Review.Where(r => r.ClientId == client.UserId).OrderByDescending(r => r.ReviewId).ToListAsync();
                return View("Reviews", existingReviews);
            }
            if (!ModelState.IsValid)
            {
                var reviews = await _context.Review.Where(r => r.ClientId == client.UserId).OrderByDescending(r => r.ReviewId).ToListAsync();
                return View("Reviews", reviews);
            }
            var review = new Review
            {
                Rate = rating,
                Comment = comment,
                ClientId = client.UserId
            };
            _context.Review.Add(review);
            await _context.SaveChangesAsync();
            return RedirectToAction("Reviews");
        }
        private bool ClientExists(int id)
        {
            return _context.Client.Any(e => e.UserId == id);
        }
    }
}
