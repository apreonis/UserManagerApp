using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementApp.Models;

namespace UserManagementApp.Controllers
{
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId == null) return RedirectToAction("Login", "Account");

            var users = await _context.Users
                .OrderByDescending(u => u.LastLogin)
                .ToListAsync();

            return View(users);
        }

        [HttpPost]
        public async Task<IActionResult> BlockUsers(int[] selectedUserIds)
        {
            if (selectedUserIds == null || selectedUserIds.Length == 0)
            {
                TempData["ErrorMessage"] = "No users selected";
                return RedirectToAction("Index");
            }

            var usersToBlock = await _context.Users
                .Where(u => selectedUserIds.Contains(u.Id))
                .ToListAsync();

            foreach (var user in usersToBlock)
            {
                user.Status = UserStatus.Blocked;
            }

            await _context.SaveChangesAsync();

            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId != null && selectedUserIds.Contains(currentUserId.Value))
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }

            TempData["SuccessMessage"] = $"Blocked {usersToBlock.Count} user(s)";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> UnblockUsers(int[] selectedUserIds)
        {
            if (selectedUserIds == null || selectedUserIds.Length == 0)
            {
                TempData["ErrorMessage"] = "No users selected";
                return RedirectToAction("Index");
            }

            var usersToUnblock = await _context.Users
                .Where(u => selectedUserIds.Contains(u.Id) && u.Status == UserStatus.Blocked)
                .ToListAsync();

            foreach (var user in usersToUnblock)
            {
                user.Status = UserStatus.Active;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Unblocked {usersToUnblock.Count} user(s)";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUsers(int[] selectedUserIds)
        {
            if (selectedUserIds == null || selectedUserIds.Length == 0)
            {
                TempData["ErrorMessage"] = "No users selected";
                return RedirectToAction("Index");
            }

            var usersToDelete = await _context.Users
                .Where(u => selectedUserIds.Contains(u.Id))
                .ToListAsync();

            _context.Users.RemoveRange(usersToDelete);
            await _context.SaveChangesAsync();

            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId != null && selectedUserIds.Contains(currentUserId.Value))
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Account");
            }

            TempData["SuccessMessage"] = $"Deleted {usersToDelete.Count} user(s)";
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUnverified()
        {
            var unverifiedUsers = await _context.Users
                .Where(u => u.Status == UserStatus.Unverified)
                .ToListAsync();

            var count = unverifiedUsers.Count;

            if (count > 0)
            {
                _context.Users.RemoveRange(unverifiedUsers);
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = $"Deleted {count} unverified user(s)";
            return RedirectToAction("Index");
        }
    }
}