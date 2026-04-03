using ComputerClubBooking.Data;
using ComputerClubBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComputerClubBooking.Controllers;

[Authorize(Policy = "RequireAdmin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalClubs = await _context.Clubs.CountAsync();
        ViewBag.TotalComputers = await _context.Computers.CountAsync();
        ViewBag.TotalBookings = await _context.Bookings.CountAsync();
        ViewBag.TotalUsers = await _userManager.Users.CountAsync();
        ViewBag.ActiveBookings = await _context.Bookings.CountAsync(b => b.Status == BookingStatus.Active);
        ViewBag.PendingBookings = await _context.Bookings.CountAsync(b => b.Status == BookingStatus.Pending);
        ViewBag.PendingReviews = await _context.Reviews.CountAsync(r => !r.IsApproved);
        ViewBag.TotalRevenue = await _context.Bookings
            .Where(b => b.Status == BookingStatus.Completed)
            .SumAsync(b => (decimal?)b.TotalCost) ?? 0;

        ViewBag.RecentBookings = await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Computer).ThenInclude(c => c!.Club)
            .OrderByDescending(b => b.CreatedAt)
            .Take(5)
            .ToListAsync();

        return View();
    }

    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users.ToListAsync();
        var userRoles = new Dictionary<string, IList<string>>();

        foreach (var user in users)
            userRoles[user.Id] = await _userManager.GetRolesAsync(user);

        ViewBag.UserRoles = userRoles;
        ViewBag.Roles = await _roleManager.Roles.Select(r => r.Name).ToListAsync();

        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string userId, string newRole)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return NotFound();

        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        await _userManager.AddToRoleAsync(user, newRole);

        TempData["Success"] = $"Роль пользователя {user.FullName} изменена на '{newRole}'.";
        return RedirectToAction(nameof(Users));
    }
}
