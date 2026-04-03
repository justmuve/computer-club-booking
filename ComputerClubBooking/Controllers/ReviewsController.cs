using ComputerClubBooking.Data;
using ComputerClubBooking.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ComputerClubBooking.Controllers;

public class ReviewsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ReviewsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(int? clubId)
    {
        var query = _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Club)
            .Where(r => r.IsApproved)
            .AsQueryable();

        if (clubId.HasValue)
            query = query.Where(r => r.ClubId == clubId.Value);

        ViewBag.Clubs = new SelectList(await _context.Clubs.ToListAsync(), "Id", "Name", clubId);
        ViewBag.SelectedClub = clubId;

        return View(await query.OrderByDescending(r => r.CreatedAt).ToListAsync());
    }

    [Authorize(Policy = "RequireManager")]
    public async Task<IActionResult> Moderation()
    {
        var reviews = await _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Club)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        return View(reviews);
    }

    [HttpPost]
    [Authorize(Policy = "RequireManager")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null) return NotFound();
        review.IsApproved = true;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Отзыв одобрен.";
        return RedirectToAction(nameof(Moderation));
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Create(int? clubId)
    {
        ViewBag.Clubs = new SelectList(await _context.Clubs.Where(c => c.IsActive).ToListAsync(), "Id", "Name", clubId);
        return View(new Review { ClubId = clubId ?? 0 });
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Review review)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Clubs = new SelectList(await _context.Clubs.Where(c => c.IsActive).ToListAsync(), "Id", "Name", review.ClubId);
            return View(review);
        }

        review.UserId = _userManager.GetUserId(User)!;
        review.CreatedAt = DateTime.UtcNow;
        review.IsApproved = false;

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Отзыв отправлен на модерацию.";
        return RedirectToAction(nameof(Index), new { clubId = review.ClubId });
    }

    [HttpGet]
    [Authorize(Policy = "RequireAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await _context.Reviews
            .Include(r => r.User)
            .Include(r => r.Club)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (review == null) return NotFound();
        return View(review);
    }

    [HttpPost, ActionName("Delete")]
    [Authorize(Policy = "RequireAdmin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review != null)
        {
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
        }
        TempData["Success"] = "Отзыв удалён.";
        return RedirectToAction(nameof(Moderation));
    }
}
