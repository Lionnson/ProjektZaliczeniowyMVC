using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProbaStudio.Data;
using ProbaStudio.Models;
using ProbaStudio.ViewModels;

namespace ProbaStudio.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class DashboardController(ApplicationDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;
        return View(new Dashboard(
            await db.Services.CountAsync(s => s.IsActive),
            await db.Reservations.CountAsync(r => r.Status == ReservationStatus.Pending),
            await db.Reservations.CountAsync(r => r.Status == ReservationStatus.Approved && r.TimeSlot.StartDateTime > now),
            await db.Reservations.CountAsync(),
            await db.Reservations.Include(r => r.Service).Include(r => r.User).Include(r => r.TimeSlot)
                .OrderByDescending(r => r.CreatedAt).Take(5).ToListAsync()));
    }
}
