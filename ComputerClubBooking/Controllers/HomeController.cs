using ComputerClubBooking.Data;
using ComputerClubBooking.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ComputerClubBooking.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var clubs = await _context.Clubs
            .Where(c => c.IsActive)
            .Include(c => c.Reviews.Where(r => r.IsApproved))
            .Include(c => c.Computers)
            .Take(6)
            .ToListAsync();

        ViewBag.TotalClubs = await _context.Clubs.CountAsync(c => c.IsActive);
        ViewBag.TotalComputers = await _context.Computers.CountAsync(c => c.IsAvailable);
        ViewBag.TotalBookings = await _context.Bookings.CountAsync();

        return View(clubs);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
