using ComputerClubBooking.Data;
using ComputerClubBooking.Models;
using ComputerClubBooking.Models.ViewModels;
using ComputerClubBooking.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ComputerClubBooking.Controllers;

[Authorize]
public class BookingsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IExcelService _excelService;

    public BookingsController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IExcelService excelService)
    {
        _context = context;
        _userManager = userManager;
        _excelService = excelService;
    }

    [Authorize(Policy = "RequireManager")]
    public async Task<IActionResult> Index(BookingStatus? status, DateTime? from, DateTime? to)
    {
        var query = _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Computer).ThenInclude(c => c!.Club)
            .Include(b => b.Tariff)
            .AsQueryable();

        if (status.HasValue) query = query.Where(b => b.Status == status.Value);
        if (from.HasValue) query = query.Where(b => b.StartTime >= from.Value);
        if (to.HasValue) query = query.Where(b => b.EndTime <= to.Value);

        ViewBag.StatusFilter = status;
        return View(await query.OrderByDescending(b => b.CreatedAt).ToListAsync());
    }

    public async Task<IActionResult> MyBookings()
    {
        var userId = _userManager.GetUserId(User);
        var bookings = await _context.Bookings
            .Include(b => b.Computer).ThenInclude(c => c!.Club)
            .Include(b => b.Tariff)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
        return View(bookings);
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = _userManager.GetUserId(User);
        var isManager = User.IsInRole("Администратор") || User.IsInRole("Менеджер");

        var booking = await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Computer).ThenInclude(c => c!.Club)
            .Include(b => b.Tariff)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return NotFound();
        if (!isManager && booking.UserId != userId) return Forbid();

        return View(booking);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? computerId)
    {
        var model = new BookingCreateViewModel
        {
            Clubs = new SelectList(await _context.Clubs.Where(c => c.IsActive).ToListAsync(), "Id", "Name"),
            Tariffs = new SelectList(await _context.Tariffs.Where(t => t.IsActive).ToListAsync(), "Id", "Name")
        };

        if (computerId.HasValue)
        {
            var computer = await _context.Computers.Include(c => c.Club).FirstOrDefaultAsync(c => c.Id == computerId.Value);
            if (computer != null)
            {
                model.ComputerId = computer.Id;
                model.ClubId = computer.ClubId;
                model.Computers = new SelectList(
                    await _context.Computers.Where(c => c.ClubId == computer.ClubId && c.IsAvailable).ToListAsync(),
                    "Id", "Name", computerId);
            }
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingCreateViewModel model)
    {
        if (model.EndTime <= model.StartTime)
            ModelState.AddModelError(string.Empty, "Время окончания должно быть позже времени начала.");

        if (!ModelState.IsValid)
        {
            model.Clubs = new SelectList(await _context.Clubs.Where(c => c.IsActive).ToListAsync(), "Id", "Name", model.ClubId);
            model.Computers = new SelectList(await _context.Computers.Where(c => c.ClubId == model.ClubId && c.IsAvailable).ToListAsync(), "Id", "Name", model.ComputerId);
            model.Tariffs = new SelectList(await _context.Tariffs.Where(t => t.IsActive).ToListAsync(), "Id", "Name", model.TariffId);
            return View(model);
        }

        var tariff = await _context.Tariffs.FindAsync(model.TariffId);
        var hours = (decimal)(model.EndTime - model.StartTime).TotalHours;
        var totalCost = hours * (tariff?.HourlyRate ?? 0);

        var booking = new Booking
        {
            UserId = _userManager.GetUserId(User)!,
            ComputerId = model.ComputerId,
            TariffId = model.TariffId,
            StartTime = model.StartTime,
            EndTime = model.EndTime,
            TotalCost = totalCost,
            Notes = model.Notes,
            Status = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Бронирование успешно создано.";
        return RedirectToAction(nameof(MyBookings));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = _userManager.GetUserId(User);
        var isManager = User.IsInRole("Администратор") || User.IsInRole("Менеджер");

        var booking = await _context.Bookings
            .Include(b => b.Computer)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return NotFound();
        if (!isManager && (booking.UserId != userId || booking.Status != BookingStatus.Pending))
            return Forbid();

        ViewBag.Tariffs = new SelectList(await _context.Tariffs.Where(t => t.IsActive).ToListAsync(), "Id", "Name", booking.TariffId);
        return View(booking);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Booking booking)
    {
        if (id != booking.Id) return BadRequest();

        var existing = await _context.Bookings.FindAsync(id);
        if (existing == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        var isManager = User.IsInRole("Администратор") || User.IsInRole("Менеджер");
        if (!isManager && existing.UserId != userId) return Forbid();

        existing.StartTime = booking.StartTime;
        existing.EndTime = booking.EndTime;
        existing.TariffId = booking.TariffId;
        existing.Notes = booking.Notes;

        if (isManager)
            existing.Status = booking.Status;

        var tariff = await _context.Tariffs.FindAsync(existing.TariffId);
        var hours = (decimal)(existing.EndTime - existing.StartTime).TotalHours;
        existing.TotalCost = hours * (tariff?.HourlyRate ?? 0);

        await _context.SaveChangesAsync();
        TempData["Success"] = "Бронирование обновлено.";
        return isManager ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(MyBookings));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = _userManager.GetUserId(User);
        var isManager = User.IsInRole("Администратор") || User.IsInRole("Менеджер");

        var booking = await _context.Bookings
            .Include(b => b.Computer).ThenInclude(c => c!.Club)
            .Include(b => b.Tariff)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return NotFound();
        if (!isManager && booking.UserId != userId) return Forbid();

        return View(booking);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = _userManager.GetUserId(User);
        var isManager = User.IsInRole("Администратор") || User.IsInRole("Менеджер");

        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null) return NotFound();
        if (!isManager && booking.UserId != userId) return Forbid();

        if (isManager)
            _context.Bookings.Remove(booking);
        else
        {
            booking.Status = BookingStatus.Cancelled;
            await _context.SaveChangesAsync();
        }

        await _context.SaveChangesAsync();
        TempData["Success"] = isManager ? "Бронирование удалено." : "Бронирование отменено.";
        return isManager ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(MyBookings));
    }

    [Authorize(Policy = "RequireManager")]
    public async Task<IActionResult> ExportToExcel()
    {
        var bookings = await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Computer).ThenInclude(c => c!.Club)
            .Include(b => b.Tariff)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        var bytes = _excelService.ExportBookings(bookings);
        return File(bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"bookings_{DateTime.Now:yyyyMMdd}.xlsx");
    }

    [HttpGet]
    public async Task<JsonResult> GetComputers(int clubId)
    {
        var computers = await _context.Computers
            .Where(c => c.ClubId == clubId && c.IsAvailable)
            .Select(c => new { c.Id, c.Name, c.Number, c.HourlyRate })
            .ToListAsync();
        return Json(computers);
    }
}
