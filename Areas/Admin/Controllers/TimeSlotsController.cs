using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProbaStudio.Data;
using ProbaStudio.Models;
using ProbaStudio.ViewModels;

namespace ProbaStudio.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class TimeSlotsController(ApplicationDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index() =>
        View(await db.TimeSlots.Include(t => t.Service).Include(t => t.Reservations)
            .OrderBy(t => t.StartDateTime).ThenBy(t => t.Service.Name).ToListAsync());

    private async Task<IActionResult> ShowForm(TimeSlotForm form)
    {
        form.Rooms = await db.Services.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync();
        return View("Form", form);
    }

    [HttpGet]
    public Task<IActionResult> Create() => ShowForm(new TimeSlotForm());

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var slot = await db.TimeSlots.FindAsync(id);
        if (slot == null) return NotFound();
        if (await db.Reservations.AnyAsync(r => r.TimeSlotId == id)) return Locked();
        return await ShowForm(new TimeSlotForm
        {
            ServiceId = slot.ServiceId,
            Date = DateOnly.FromDateTime(slot.StartDateTime),
            Time = TimeOnly.FromDateTime(slot.StartDateTime)
        });
    }

    [HttpPost]
    public Task<IActionResult> Create(TimeSlotForm form) => Save(null, form);

    [HttpPost]
    public Task<IActionResult> Edit([FromRoute] int id, TimeSlotForm form) => Save(id, form);

    private async Task<IActionResult> Save(int? id, TimeSlotForm form)
    {
        if (!ModelState.IsValid) return await ShowForm(form);
        await using var transaction = await db.Database.BeginTransactionAsync();
        var slot = id == null ? new TimeSlot() : await db.TimeSlots.FindAsync(id);
        if (slot == null) return NotFound();
        if (id != null && await db.Reservations.AnyAsync(r => r.TimeSlotId == id)) return Locked();

        var start = form.Date!.Value.ToDateTime(form.Time!.Value);
        if (!await db.Services.AnyAsync(s => s.Id == form.ServiceId && s.IsActive))
            ModelState.AddModelError("ServiceId", "Wybierz aktywną salę.");
        if (start <= DateTime.Now || start > DateTime.MaxValue.AddHours(-1) || start.Ticks % TimeSpan.TicksPerMinute != 0)
            ModelState.AddModelError("Date", "Wybierz poprawny termin w przyszłości.");
        if (!ModelState.IsValid) return await ShowForm(form);

        var end = start.AddHours(1);
        if (await db.TimeSlots.AnyAsync(t => t.Id != slot.Id && t.ServiceId == form.ServiceId &&
                t.StartDateTime < end && t.EndDateTime > start))
        {
            ModelState.AddModelError("Time", "Termin pokrywa się z innym terminem tej sali.");
            return await ShowForm(form);
        }

        slot.ServiceId = form.ServiceId!.Value;
        slot.StartDateTime = start;
        slot.EndDateTime = end;
        if (id == null) db.TimeSlots.Add(slot);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Message"] = "Termin został zapisany.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var slot = await db.TimeSlots.FindAsync(id);
        if (slot == null) return NotFound();
        if (await db.Reservations.AnyAsync(r => r.TimeSlotId == id)) return Locked();
        db.TimeSlots.Remove(slot);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Message"] = "Termin został usunięty.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Locked()
    {
        TempData["Error"] = "Terminu z historią rezerwacji nie można zmienić ani usunąć.";
        return RedirectToAction(nameof(Index));
    }
}
