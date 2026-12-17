using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProbaStudio.Data;
using ProbaStudio.Models;
using ProbaStudio.ViewModels;

namespace ProbaStudio.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class ReservationsController(ApplicationDbContext db) : Controller
{
    private IQueryable<Reservation> Bookings() =>
        db.Reservations.Include(r => r.Service).Include(r => r.User).Include(r => r.TimeSlot);

    [HttpGet]
    public async Task<IActionResult> Index() =>
        View(await Bookings().OrderByDescending(r => r.CreatedAt).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var booking = await Bookings().SingleOrDefaultAsync(r => r.Id == id);
        return booking == null ? NotFound() : View(booking);
    }

    [HttpPost]
    public Task<IActionResult> Approve([FromRoute] int id, int slotId) =>
        ChangeStatus(id, slotId, ReservationStatus.Approved, "Rezerwacja została zatwierdzona.");

    [HttpPost]
    public Task<IActionResult> Reject([FromRoute] int id, int slotId) =>
        ChangeStatus(id, slotId, ReservationStatus.Rejected, "Rezerwacja została odrzucona.");

    [HttpPost]
    public Task<IActionResult> Cancel([FromRoute] int id, int slotId) =>
        ChangeStatus(id, slotId, ReservationStatus.Cancelled, "Rezerwacja została anulowana.");

    private async Task<IActionResult> ChangeStatus(int id, int slotId, ReservationStatus status, string message)
    {
        var booking = await Bookings().SingleOrDefaultAsync(r => r.Id == id);
        if (booking == null) return NotFound();
        if (!booking.IsActive || slotId != booking.TimeSlotId ||
            (status != ReservationStatus.Cancelled && booking.Status != ReservationStatus.Pending))
        {
            TempData["Error"] = "Termin lub status rezerwacji uległ zmianie. Sprawdź aktualne dane.";
            return RedirectToAction(nameof(Index));
        }
        booking.Status = status;
        try
        {
            await db.SaveChangesAsync();
            TempData["Message"] = message;
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "Dane rezerwacji uległy zmianie. Sprawdź aktualny termin i status.";
        }
        return RedirectToAction(nameof(Index));
    }
}
