using Microsoft.AspNetCore.Mvc;
using Project.Models;
using System.Text.RegularExpressions;

namespace Project.Controllers
{
    public class AccountsController : Controller
    {
        private readonly StoreContext _context;

        public AccountsController(StoreContext context)
        {
            _context = context;
        }
        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Name == username && u.Password == password);
            if (user == null)
            {
                ViewBag.Error = "Invalid username or password.";
                return View();
            }
            HttpContext.Session.SetString("Username", user.Name);
            string role;
            if (user is Admin admin)
            {
                role = admin.RoleAdmin;
            }
            else
            {
                role = user.Role;
            }
            HttpContext.Session.SetString("Role", role);
            switch (role)
            {
                case "SuperAdmin":
                    return RedirectToAction("Index", "Admins");
                case "Admin":
                    return RedirectToAction("Index", "Admins");
                case "Moderator":
                    return RedirectToAction("Index", "Admins");
                case "Editor":
                    return RedirectToAction("Index", "Admins");
                case "Courier":
                    return RedirectToAction("Deliveries", "Couriers");
                case "Client":
                    return RedirectToAction("Catalog", "Products");
                default:
                    return RedirectToAction("Index", "Home");
            }
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public IActionResult Registration()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registration(string username, string email, int phoneNumber, string address, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || phoneNumber == 0 || string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Please fill in all fields.";
                return View();
            }
            if (password != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                return View();
            }
            if (_context.Users.Any(u => u.Name == username) || _context.Users.Any(u => u.Password == password) || _context.Users.Any(u => u.Email == email) || _context.Users.Any(u => u.PhoneNumber == phoneNumber))
            {
                ViewBag.Error = "Such data already exists.";
                return View();
            }
            var passwordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$";
            if (!Regex.IsMatch(password, passwordPattern))
            {
                ViewBag.Error = "Password must be at least 8 characters long, contain at least one uppercase letter, one lowercase letter, and one digit.";
                return View();
            }
            var client = new Client
            {
                Name = username,
                Email = email,
                PhoneNumber = phoneNumber,
                Address = address,
                Password = password,
                Role = "Client"
            };
            _context.Users.Add(client);
            await _context.SaveChangesAsync();
            HttpContext.Session.SetString("Username", client.Name);
            HttpContext.Session.SetString("Role", client.Role);
            return RedirectToAction("Catalog", "Products");
        }
    }
}