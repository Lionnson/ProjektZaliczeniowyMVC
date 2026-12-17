using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProbaStudio.Data;
using ProbaStudio.Models;
using ProbaStudio.ViewModels;

namespace ProbaStudio.Areas.Admin.Controllers;

[Area("Admin"), Authorize(Roles = "Admin")]
public class ServicesController(ApplicationDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await db.Services.OrderBy(s => s.Name).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var room = await db.Services.FindAsync(id);
        if (room == null) return NotFound();
        ViewBag.HasSlots = await db.TimeSlots.AnyAsync(t => t.ServiceId == id);
        return View(room);
    }

    [HttpGet]
    public IActionResult Create() => View("Form", new ServiceForm());

    [HttpPost]
    public Task<IActionResult> Create(ServiceForm form) => Save(new Service(), form);

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var room = await db.Services.FindAsync(id);
        if (room == null) return NotFound();
        var parts = room.Description.Split('\n', 2);
        return View("Form", new ServiceForm
        {
            Name = room.Name, Description = parts[0], Equipment = parts.ElementAtOrDefault(1) ?? "",
            Price = room.Price, IsActive = room.IsActive
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit([FromRoute] int id, ServiceForm form)
    {
        var room = await db.Services.FindAsync(id);
        if (room == null) return NotFound();
        return await Save(room, form);
    }

    private async Task<IActionResult> Save(Service room, ServiceForm form)
    {
        if (form.Price is decimal price && decimal.Round(price, 2) != price)
            ModelState.AddModelError("Price", "Podaj najwyżej dwie cyfry po przecinku.");
        if (!ModelState.IsValid) return View("Form", form);
        room.Name = form.Name.Trim();
        room.Description = form.Description.Trim().ReplaceLineEndings(" ") + "\n" + form.Equipment.Trim();
        room.Price = form.Price!.Value;
        room.IsActive = form.IsActive;
        if (room.Id == 0) db.Services.Add(room);
        await db.SaveChangesAsync();
        TempData["Message"] = "Dane sali zostały zapisane.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        var room = await db.Services.FindAsync(id);
        if (room == null) return NotFound();
        if (await db.TimeSlots.AnyAsync(t => t.ServiceId == id) || await db.Reservations.AnyAsync(r => r.ServiceId == id))
        {
            TempData["Error"] = "Sala ma powiązane terminy. Możesz ją dezaktywować w formularzu edycji.";
            return RedirectToAction(nameof(Details), new { id });
        }
        db.Services.Remove(room);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Message"] = "Sala została usunięta.";
        return RedirectToAction(nameof(Index));
    }
}
