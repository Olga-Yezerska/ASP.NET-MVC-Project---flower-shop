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
    public class ProductsController : Controller
    {
        private readonly StoreContext _context;
        public ProductsController(StoreContext context)
        {
            _context = context;
        }
        // GET: Products
        public async Task<IActionResult> Index()
        {
            return View(await _context.Products.ToListAsync());
        }
        /// <summary>
        /// Показ каталогу + фільтрація
        /// </summary>
        /// <param name="category"> обрана секція - квіти чи букети </param>
        /// <param name="color"> колір для квітів </param>
        /// <param name="priceOrder"> як сортувати за ціною </param>
        /// <returns></returns>
        public async Task<IActionResult> Catalog(string category, string color, string priceOrder)
        {
            var productsQuery = _context.Products.AsQueryable(); //отримання всіх продуктів
            if (!string.IsNullOrEmpty(category) && category != "All") //фільтрація за категорією
            {
                if (category == "Flowers")
                {
                    productsQuery = productsQuery.Where(p => p is Flower);
                }
                else if (category == "Bouquets")
                {
                    productsQuery = productsQuery.Where(p => p is Bouquet);
                }
            }
            if (category == "Flowers" && !string.IsNullOrEmpty(color) && color != "All") //фільтрація за кольором для квітів
            {
                productsQuery = productsQuery.OfType<Flower>().Where(f => f.Color == color);
            }
            if (!string.IsNullOrEmpty(priceOrder)) //сортування за ціною
            {
                if (priceOrder == "LowHigh")
                {
                    productsQuery = productsQuery.OrderBy(p => p.Price);
                }
                else if (priceOrder == "HighLow")
                {
                    productsQuery = productsQuery.OrderByDescending(p => p.Price);
                }
            }
            //збереження вибраних фільтрів для відображення 
            ViewBag.SelectedCategory = category;
            ViewBag.SelectedColor = color;
            ViewBag.SelectedPriceOrder = priceOrder;
            var products = await productsQuery.ToListAsync(); //запит 
            return View(products);
        }
        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var product = await _context.Products.FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        // GET: Products/Create
        public IActionResult Create()
        {
            var newProduct = new Project.Models.Product();
            newProduct.IsAvailable = false;
            ViewBag.ProductType = string.Empty;
            ViewBag.FlowerColor = string.Empty;
            ViewBag.FlowerType = string.Empty;
            ViewBag.StemLength = 0.0;
            ViewBag.BouquetOccasion = string.Empty;
            return View(newProduct);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,Price,InStock,ImagePath")] Product product, string ProductType, string FlowerColor, string FlowerType, double? StemLength, string BouquetOccasion)
        {
            if (ProductType == "Flower")
            {
                ModelState.Remove(nameof(BouquetOccasion));
            }
            else if (ProductType == "Bouquet")
            {
                ModelState.Remove(nameof(StemLength));
                ModelState.Remove(nameof(FlowerColor));
                ModelState.Remove(nameof(FlowerType));
            }
            if (product.Price <= 0)
            {
                ModelState.AddModelError("Price", "Price must be greater than 0.");
            }

            if (product.InStock < 0)
            {
                ModelState.AddModelError("InStock", "In Stock quantity cannot be negative.");
            }
            product.IsAvailable = product.InStock > 0;
            Product finalProduct = null;
            if (string.IsNullOrEmpty(ProductType))
            {
                ModelState.AddModelError("ProductType", "Please select a product type.");
            }
            else if (ProductType == "Flower")
            {
                if (StemLength.GetValueOrDefault() <= 0)
                {
                    ModelState.AddModelError("Stemlength", "The stem length must be greater than 0.");
                }
                if (string.IsNullOrWhiteSpace(FlowerColor))
                {
                    ModelState.AddModelError("FlowerColor", "Please specify the flower color.");
                }
                if (string.IsNullOrWhiteSpace(FlowerType))
                {
                    ModelState.AddModelError("FlowerType", "Specify the type of flower.");
                }
                if (ModelState.IsValid)
                {
                    finalProduct = new Project.Models.Flower
                    {
                        Name = product.Name,
                        Description = product.Description,
                        Price = product.Price,
                        InStock = product.InStock,
                        ImagePath = product.ImagePath,
                        IsAvailable = product.IsAvailable,
                        Color = FlowerColor,
                        Type = FlowerType,
                        StemLength = (float)StemLength.Value
                    };
                }
            }
            else if (ProductType == "Bouquet")
            {
                if (string.IsNullOrWhiteSpace(BouquetOccasion))
                {
                    ModelState.AddModelError("BouquetOccasion", "Specify the occasion for the bouquet.");
                }
                if (ModelState.IsValid)
                {
                    finalProduct = new Project.Models.Bouquet
                    {
                        Name = product.Name,
                        Description = product.Description,
                        Price = product.Price,
                        InStock = product.InStock,
                        ImagePath = product.ImagePath,
                        IsAvailable = product.IsAvailable,
                        Occasion = BouquetOccasion
                    };
                }
            }
            if (ModelState.IsValid && finalProduct != null)
            {
                try
                {
                    _context.Add(finalProduct);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    if (ex.InnerException is Microsoft.Data.SqlClient.SqlException sqlEx && (sqlEx.Number == 2627 || sqlEx.Number == 2601))
                    {
                        string errorMessage = "Error: A product with this name or other unique code already exists. Please change the data.";
                        ModelState.AddModelError(string.Empty, errorMessage);
                    }
                    else
                    {
                        throw;
                    }
                }
            }
            ViewBag.ProductType = ProductType;
            ViewBag.FlowerColor = FlowerColor;
            ViewBag.FlowerType = FlowerType;
            ViewBag.Stemlength = StemLength;
            ViewBag.BouquetOccasion = BouquetOccasion;
            return View(product);
        }
        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // POST: Products/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductId,Name,Description,Price,InStock,IsAvailable,ImagePath")] Product updateProduct)
        {
            if (id != updateProduct.ProductId)
            {
                return NotFound();
            }
            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductId == id);
            if(product == null)
            {
                return NotFound();
            }
            bool productUsed = await _context.OrderItems.AnyAsync(oi => oi.ProductId == id);
            if (productUsed && product.Name != updateProduct.Name)
            {
                ModelState.AddModelError("Name", "You cannot change the product name because it is already used in orders.");
            }
            if (updateProduct.Price <= 0)
            {
                ModelState.AddModelError("Price", "Price must be greater than 0.");
            }

            if (updateProduct.InStock < 0)
            {
                ModelState.AddModelError("InStock", "In Stock quantity cannot be negative.");
            }
            updateProduct.IsAvailable = updateProduct.InStock > 0;
            if (!ModelState.IsValid)
            {
                return View(updateProduct);
            }
            try
            {
                if (productUsed)
                {
                    updateProduct.Name = product.Name;
                }

                _context.Update(updateProduct);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(updateProduct.ProductId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction("Details", new { id });
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            bool productUsed = await _context.OrderItems.AnyAsync(oi => oi.ProductId == id);
            if (productUsed)
            {
                ModelState.AddModelError("", "Product cannot be deleted because it is used in existing orders.");
                return View("Delete", product);
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    }
}
