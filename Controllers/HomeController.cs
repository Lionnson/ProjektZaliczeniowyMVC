using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProbaStudio.Data;

namespace ProbaStudio.Controllers;

public class HomeController(ApplicationDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index() =>
        View(await db.Services.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync());

    [IgnoreAntiforgeryToken]
    public IActionResult Error(int code = 500)
    {
        Response.StatusCode = code is >= 400 and <= 599 ? code : 500;
        return View(Response.StatusCode);
    }
}
