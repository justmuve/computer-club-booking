using ComputerClubBooking.Data;
using ComputerClubBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ComputerClubBooking.Controllers;

public class TariffsController : Controller
{
    private readonly ApplicationDbContext _context;

    public TariffsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Tariffs.ToListAsync());
    }

    [HttpGet]
    [Authorize(Policy = "RequireManager")]
    public IActionResult Create() => View(new Tariff());

    [HttpPost]
    [Authorize(Policy = "RequireManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Tariff tariff)
    {
        if (!ModelState.IsValid) return View(tariff);

        _context.Tariffs.Add(tariff);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Тариф успешно добавлен.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = "RequireManager")]
    public async Task<IActionResult> Edit(int id)
    {
        var tariff = await _context.Tariffs.FindAsync(id);
        if (tariff == null) return NotFound();
        return View(tariff);
    }

    [HttpPost]
    [Authorize(Policy = "RequireManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Tariff tariff)
    {
        if (id != tariff.Id) return BadRequest();
        if (!ModelState.IsValid) return View(tariff);

        _context.Tariffs.Update(tariff);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Тариф успешно обновлён.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = "RequireAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        var tariff = await _context.Tariffs.FindAsync(id);
        if (tariff == null) return NotFound();
        return View(tariff);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Policy = "RequireAdmin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var tariff = await _context.Tariffs.FindAsync(id);
        if (tariff != null)
        {
            _context.Tariffs.Remove(tariff);
            await _context.SaveChangesAsync();
        }
        TempData["Success"] = "Тариф успешно удалён.";
        return RedirectToAction(nameof(Index));
    }
}
