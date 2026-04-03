using ComputerClubBooking.Data;
using ComputerClubBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ComputerClubBooking.Controllers;

public class ComputersController : Controller
{
    private readonly ApplicationDbContext _context;

    public ComputersController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? clubId, ComputerType? type, bool? available)
    {
        var query = _context.Computers
            .Include(c => c.Club)
            .AsQueryable();

        if (clubId.HasValue)
            query = query.Where(c => c.ClubId == clubId.Value);
        if (type.HasValue)
            query = query.Where(c => c.ComputerType == type.Value);
        if (available.HasValue)
            query = query.Where(c => c.IsAvailable == available.Value);

        ViewBag.Clubs = new SelectList(await _context.Clubs.ToListAsync(), "Id", "Name", clubId);
        ViewBag.SelectedClub = clubId;
        ViewBag.SelectedType = type;
        ViewBag.SelectedAvailable = available;

        return View(await query.OrderBy(c => c.ClubId).ThenBy(c => c.Number).ToListAsync());
    }

    public async Task<IActionResult> Details(int id)
    {
        var computer = await _context.Computers
            .Include(c => c.Club)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (computer == null) return NotFound();
        return View(computer);
    }

    [HttpGet]
    [Authorize(Policy = "RequireManager")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Clubs = new SelectList(await _context.Clubs.ToListAsync(), "Id", "Name");
        return View(new Computer());
    }

    [HttpPost]
    [Authorize(Policy = "RequireManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Computer computer)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Clubs = new SelectList(await _context.Clubs.ToListAsync(), "Id", "Name");
            return View(computer);
        }

        _context.Computers.Add(computer);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Компьютер успешно добавлен.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = "RequireManager")]
    public async Task<IActionResult> Edit(int id)
    {
        var computer = await _context.Computers.FindAsync(id);
        if (computer == null) return NotFound();
        ViewBag.Clubs = new SelectList(await _context.Clubs.ToListAsync(), "Id", "Name", computer.ClubId);
        return View(computer);
    }

    [HttpPost]
    [Authorize(Policy = "RequireManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Computer computer)
    {
        if (id != computer.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            ViewBag.Clubs = new SelectList(await _context.Clubs.ToListAsync(), "Id", "Name", computer.ClubId);
            return View(computer);
        }

        _context.Computers.Update(computer);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Данные компьютера обновлены.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = "RequireAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        var computer = await _context.Computers
            .Include(c => c.Club)
            .FirstOrDefaultAsync(c => c.Id == id);
        if (computer == null) return NotFound();
        return View(computer);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Policy = "RequireAdmin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var computer = await _context.Computers.FindAsync(id);
        if (computer != null)
        {
            _context.Computers.Remove(computer);
            await _context.SaveChangesAsync();
        }
        TempData["Success"] = "Компьютер успешно удалён.";
        return RedirectToAction(nameof(Index));
    }
}
