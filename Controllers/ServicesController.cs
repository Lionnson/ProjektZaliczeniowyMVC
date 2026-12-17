using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProbaStudio.Data;

namespace ProbaStudio.Controllers;

public class ServicesController(ApplicationDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index() =>
        View(await db.Services.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync());
}
