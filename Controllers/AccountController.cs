using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Quiz_platfrom.Data;
using Quiz_platfrom.Models;
using System.Security.Claims;

namespace Quiz_platfrom.Controllers {
    public class AccountController : Controller {
        private readonly ApplicationDbContext _db;
        private readonly PasswordHasher<User> _hasher = new();

        public AccountController(ApplicationDbContext db) => _db = db;

        [HttpGet]
        public IActionResult Register() => View();
        [HttpGet]
        public IActionResult Login() => View();
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string email, string password, string? displayName) {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) {
                ModelState.AddModelError("", "Email and password required");
                return View();
            }

            if (_db.Users.Any(u => u.Email == email)) {
                ModelState.AddModelError("", "Email already registered");
                return View();
            }

            var user = new User { Email = email, DisplayName = displayName };
            user.PasswordHash = _hasher.HashPassword(user, password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // optional: auto-sign-in after register
            await SignInUserAsync(user);

            return RedirectToAction("Index", "Quiz");
        }

        public IActionResult Login(string email, string password, string? returnUrl) {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) {
                ViewBag.Error = "Email and password required";
                return View();
            }

            var user = _db.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) {
                ViewBag.Error = "Invalid credentials";
                return View();
            }

            // ✅ verify hashed password (DO NOT compare strings)
            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (result != PasswordVerificationResult.Success &&
                result != PasswordVerificationResult.SuccessRehashNeeded) {
                ViewBag.Error = "Invalid credentials";
                return View();
            }

            // (optional) if SuccessRehashNeeded, rehash & save
            if (result == PasswordVerificationResult.SuccessRehashNeeded) {
                user.PasswordHash = hasher.HashPassword(user, password); 
                _db.SaveChanges();
            }

            // You said no cookies—so just session:
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserEmail", user.Email);

            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Quiz");
        }



        private async Task SignInUserAsync(User user) {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.DisplayName ?? user.Email)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout() {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home", new { area = "" });
        }
    }
}
