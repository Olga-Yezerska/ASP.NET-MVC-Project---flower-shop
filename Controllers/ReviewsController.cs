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
    public class ReviewsController : Controller
    {
        private readonly StoreContext _context;
        public ReviewsController(StoreContext context)
        {
            _context = context;
        }
        // GET: Reviews
        public async Task<IActionResult> Index()
        {
            return View(await _context.Review.ToListAsync());
        }
        // GET: Reviews/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReviewId,Rate,Comment,ClientId")] Review review)
        {
            ModelState.Remove("Client");
            var client = await _context.Client.FindAsync(review.ClientId);
            if (client == null)
            {
                ModelState.AddModelError("ClientId", "Invalid ClientId");
            }
            if(review.Rate > 5 || review.Rate < 1)
            {
                ModelState.AddModelError("Rate", "Invalid Rate");
            }
            if (!ModelState.IsValid)
            {
                return View(review);
            }
            _context.Add(review);
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id = review.ReviewId });
        }
        // GET: Reviews/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var review = await _context.Review.FirstOrDefaultAsync(m => m.ReviewId == id);
            if (review == null)
            {
                return NotFound();
            }
            return View(review);
        }
        // POST: Reviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var review = await _context.Review.FindAsync(id);
            if (review != null)
            {
                _context.Review.Remove(review);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();

            }
            var review = await _context.Review
                .Include(r => r.Client)
                .FirstOrDefaultAsync(m => m.ReviewId == id);
            if (review == null)
            {
                return NotFound();

            }
            return View(review);
        }
            private bool ReviewExists(int id)
        {
            return _context.Review.Any(e => e.ReviewId == id);
        }
    }
}
