using ComputerClubBooking.Data;
using ComputerClubBooking.Models;
using ComputerClubBooking.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComputerClubBooking.Controllers;

public class ClubsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IExcelService _excelService;

    public ClubsController(ApplicationDbContext context, IExcelService excelService)
    {
        _context = context;
        _excelService = excelService;
    }

    public async Task<IActionResult> Index(string? search, string? city)
    {
        var query = _context.Clubs
            .Include(c => c.Computers)
            .Include(c => c.Reviews.Where(r => r.IsApproved))
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(c => c.Name.Contains(search) || c.Address.Contains(search));

        if (!string.IsNullOrEmpty(city))
            query = query.Where(c => c.City == city);

        ViewBag.Cities = await _context.Clubs.Select(c => c.City).Distinct().ToListAsync();
        ViewBag.Search = search;
        ViewBag.City = city;

        return View(await query.ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var club = await _context.Clubs
            .Include(c => c.Computers)
            .Include(c => c.Reviews.Where(r => r.IsApproved))
                .ThenInclude(r => r.User)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (club == null) return NotFound();
        return View(club);
    }

    [HttpGet]
    [Authorize(Policy = "RequireManager")]
    public IActionResult Create() => View(new Club());

    [HttpPost]
    [Authorize(Policy = "RequireManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Club club)
    {
        if (!ModelState.IsValid) return View(club);

        _context.Clubs.Add(club);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Клуб успешно добавлен.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = "RequireManager")]
    public async Task<IActionResult> Edit(int id)
    {
        var club = await _context.Clubs.FindAsync(id);
        if (club == null) return NotFound();
        return View(club);
    }

    [HttpPost]
    [Authorize(Policy = "RequireManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Club club)
    {
        if (id != club.Id) return BadRequest();
        if (!ModelState.IsValid) return View(club);

        _context.Clubs.Update(club);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Клуб успешно обновлён.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = "RequireAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        var club = await _context.Clubs
            .Include(c => c.Computers)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (club == null) return NotFound();
        return View(club);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Policy = "RequireAdmin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var club = await _context.Clubs.FindAsync(id);
        if (club != null)
        {
            _context.Clubs.Remove(club);
            await _context.SaveChangesAsync();
        }
        TempData["Success"] = "Клуб успешно удалён.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "RequireManager")]
    public async Task<IActionResult> ExportToExcel()
    {
        var clubs = await _context.Clubs.ToListAsync();
        var bytes = _excelService.ExportClubs(clubs);
        return File(bytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"clubs_{DateTime.Now:yyyyMMdd}.xlsx");
    }

    [HttpGet]
    [Authorize(Policy = "RequireManager")]
    public IActionResult ImportFromExcel() => View();

    [HttpPost]
    [Authorize(Policy = "RequireManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportFromExcel(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Файл не выбран или пустой.");
            return View();
        }

        if (!file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(string.Empty, "Поддерживаются только файлы .xlsx");
            return View();
        }

        using var stream = file.OpenReadStream();
        var clubs = _excelService.ImportClubs(stream);

        if (clubs.Count == 0)
        {
            TempData["Warning"] = "Файл не содержит данных для импорта.";
            return RedirectToAction(nameof(Index));
        }

        await _context.Clubs.AddRangeAsync(clubs);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Успешно импортировано {clubs.Count} клубов.";
        return RedirectToAction(nameof(Index));
    }
}
