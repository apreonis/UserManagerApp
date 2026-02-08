using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementApp.Models;
using UserManagementApp.Services;

namespace UserManagementApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public AccountController(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (user == null)
                {
                    TempData["ErrorMessage"] = "Invalid email or password";
                    return View();
                }

                if (user.Status == UserStatus.Blocked)
                {
                    TempData["ErrorMessage"] = "Account blocked";
                    return View();
                }

                var passwordHash = HashPassword(password);
                if (user.PasswordHash != passwordHash)
                {
                    TempData["ErrorMessage"] = "Invalid email or password";
                    return View();
                }

                user.LastLogin = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                HttpContext.Session.SetInt32("UserId", user.Id);
                return RedirectToAction("Index", "Users");
            }
            catch
            {
                TempData["ErrorMessage"] = "Login failed";
                return View();
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string name, string email, string password)
        {
            try
            {
                var verificationToken = Guid.NewGuid().ToString();

                var user = new User
                {
                    Name = name,
                    Email = email,
                    PasswordHash = HashPassword(password),
                    Status = UserStatus.Unverified,
                    RegisteredAt = DateTime.UtcNow,
                    EmailVerificationToken = verificationToken,
                    EmailVerificationTokenExpiry = DateTime.UtcNow.AddHours(24)
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                var verificationLink = Url.Action("VerifyEmail", "Account",
                    new { token = verificationToken }, Request.Scheme);

                _ = Task.Run(() => _emailService.SendVerificationEmailAsync(email, verificationLink));

                TempData["SuccessMessage"] = "Registration successful";
                return RedirectToAction("Login");
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException != null &&
                    (ex.InnerException.Message.Contains("IX_Users_Email") ||
                     ex.InnerException.Message.ToLower().Contains("unique constraint") ||
                     ex.InnerException.Message.ToLower().Contains("duplicate")))
                {
                    TempData["ErrorMessage"] = "Email already registered";
                    return View();
                }

                TempData["ErrorMessage"] = "Database error during registration";
                return View();
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Registration failed";
                return View();
            }
        }

        [HttpGet]
        public async Task<IActionResult> VerifyEmail(string token)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.EmailVerificationToken == token);

                if (user == null || user.EmailVerificationTokenExpiry < DateTime.UtcNow)
                {
                    TempData["ErrorMessage"] = "Invalid token";
                    return RedirectToAction("Login");
                }

                if (user.Status != UserStatus.Blocked)
                {
                    user.Status = UserStatus.Active;
                }

                user.EmailVerificationToken = null;
                user.EmailVerificationTokenExpiry = null;

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Email verified";
                return RedirectToAction("Login");
            }
            catch
            {
                TempData["ErrorMessage"] = "Verification failed";
                return RedirectToAction("Login");
            }
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}