using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProbaStudio.Data;
using ProbaStudio.Models;
using ProbaStudio.ViewModels;

namespace ProbaStudio.Controllers;

[Authorize]
public class ReservationsController(ApplicationDbContext db, UserManager<ApplicationUser> users) : Controller
{
    private IQueryable<Reservation> MyReservations()
    {
        var userId = users.GetUserId(User);
        return db.Reservations.Include(r => r.Service).Include(r => r.TimeSlot)
            .Where(r => r.UserId == userId);
    }

    [HttpGet]
    public async Task<IActionResult> Index() =>
        View(await MyReservations().OrderByDescending(r => r.CreatedAt).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var reservation = await MyReservations().SingleOrDefaultAsync(r => r.Id == id);
        return reservation == null ? NotFound() : View(reservation);
    }

    [HttpGet]
    public async Task<IActionResult> Create([FromRoute] int id)
    {
        var room = await db.Services.SingleOrDefaultAsync(s => s.Id == id && s.IsActive);
        if (room == null) return NotFound();
        return await ShowForm(new ReservationForm { Room = room });
    }

    [HttpGet]
    public async Task<IActionResult> Edit([FromRoute] int id)
    {
        var booking = await MyReservations().SingleOrDefaultAsync(r => r.Id == id);
        if (booking == null) return NotFound();
        if (!booking.IsActive || !booking.Service.IsActive) return Unavailable();

        return await ShowForm(new ReservationForm
        {
            Room = booking.Service,
            Date = DateOnly.FromDateTime(booking.TimeSlot.StartDateTime),
            TimeSlotId = booking.TimeSlotId,
            CustomerName = booking.CustomerName,
            PhoneNumber = booking.PhoneNumber,
            Notes = booking.Notes
        }, booking.Id);
    }

    private async Task<IActionResult> ShowForm(ReservationForm form, int bookingId = 0)
    {
        var now = DateTime.Now;
        form.Slots = await db.TimeSlots
            .Where(t => t.ServiceId == form.Room.Id && t.StartDateTime > now &&
                !t.Reservations.Any(r => r.Id != bookingId &&
                    (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Approved)))
            .OrderBy(t => t.StartDateTime).ToListAsync();
        return View("Form", form);
    }

    [HttpPost]
    public Task<IActionResult> Create([FromRoute] int id, ReservationForm form) => Save(id, form, false);

    [HttpPost]
    public Task<IActionResult> Edit([FromRoute] int id, ReservationForm form) => Save(id, form, true);

    private async Task<IActionResult> Save(int id, ReservationForm form, bool editing)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        Reservation booking;
        if (editing)
        {
            var existing = await MyReservations().SingleOrDefaultAsync(r => r.Id == id);
            if (existing == null) return NotFound();
            if (!existing.IsActive || !existing.Service.IsActive) return Unavailable();
            booking = existing;
            form.Room = existing.Service;
        }
        else
        {
            var room = await db.Services.SingleOrDefaultAsync(s => s.Id == id && s.IsActive);
            if (room == null) return NotFound();
            form.Room = room;
            booking = new Reservation
            {
                UserId = users.GetUserId(User)!,
                ServiceId = room.Id,
                CreatedAt = DateTime.Now
            };
        }

        if (!ModelState.IsValid) return await ShowForm(form, booking.Id);
        var slot = await db.TimeSlots.SingleOrDefaultAsync(t => t.Id == form.TimeSlotId && t.ServiceId == form.Room.Id);
        if (slot == null || DateOnly.FromDateTime(slot.StartDateTime) != form.Date)
            ModelState.AddModelError("TimeSlotId", "Wybierz termin dla tej sali i daty.");
        else if (slot.StartDateTime <= DateTime.Now)
            ModelState.AddModelError("Date", "Wybierz termin w przyszłości.");
        else if (await db.Reservations.AnyAsync(r => r.Id != booking.Id && r.TimeSlotId == slot.Id &&
                     (r.Status == ReservationStatus.Pending || r.Status == ReservationStatus.Approved)))
            ModelState.AddModelError("TimeSlotId", "Termin jest już zajęty.");

        if (!ModelState.IsValid) return await ShowForm(form, booking.Id);
        if (booking.TimeSlotId != slot!.Id)
            booking.Status = ReservationStatus.Pending;
        booking.TimeSlotId = slot.Id;
        booking.CustomerName = form.CustomerName.Trim();
        booking.PhoneNumber = form.PhoneNumber.Trim();
        booking.Notes = form.Notes?.Trim();
        if (!editing) db.Reservations.Add(booking);

        try
        {
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            TempData["Error"] = "Nie udało się zapisać rezerwacji. Sprawdź dostępność terminu.";
            return RedirectToAction(editing ? "Edit" : "Create", new { id });
        }

        TempData["Message"] = booking.Status == ReservationStatus.Pending
            ? "Rezerwacja została zapisana i oczekuje na zatwierdzenie."
            : "Zmiany zostały zapisane.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Cancel([FromRoute] int id)
    {
        var booking = await MyReservations().SingleOrDefaultAsync(r => r.Id == id);
        if (booking == null) return NotFound();
        if (!booking.IsActive) return Unavailable();

        booking.Status = ReservationStatus.Cancelled;
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Unavailable(); }
        TempData["Message"] = "Rezerwacja została anulowana.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Unavailable()
    {
        TempData["Error"] = "Nie można już wprowadzić tej zmiany w rezerwacji.";
        return RedirectToAction(nameof(Index));
    }
}
