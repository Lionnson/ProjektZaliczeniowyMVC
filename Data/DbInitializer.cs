using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProbaStudio.Models;

namespace ProbaStudio.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider provider, bool development)
    {
        var db = provider.GetRequiredService<ApplicationDbContext>();
        var roles = provider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = provider.GetRequiredService<UserManager<ApplicationUser>>();
        await db.Database.MigrateAsync();
        await using var transaction = await db.Database.BeginTransactionAsync();

        if (!await roles.RoleExistsAsync("User") && !await db.Services.AnyAsync())
        {
            AddRoom(db, "Sala A", 45, "Dla małych zespołów.",
                "Zestaw perkusyjny, wzmacniacz gitarowy, wzmacniacz basowy, mikrofony.");
            AddRoom(db, "Sala B", 60, "Dla większych zespołów.",
                "Zestaw perkusyjny, dwa wzmacniacze gitarowe, wzmacniacz basowy, nagłośnienie wokalne.");
            AddRoom(db, "Sala C", 30, "Do ćwiczeń solo i w duecie.",
                "Podstawowe nagłośnienie, mikrofon, wzmacniacz gitarowy.");
            await db.SaveChangesAsync();
        }

        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roles.RoleExistsAsync(role))
                Check(await roles.CreateAsync(new IdentityRole(role)));
        }

        if (development)
        {
            await CreateAccount(users, "admin@proba.local", "Admin123!", "Admin");
            await CreateAccount(users, "user@proba.local", "User123!", "User");
        }
        await transaction.CommitAsync();
    }

    private static void AddRoom(ApplicationDbContext db, string name, decimal price, string purpose, string equipment)
    {
        var room = new Service { Name = name, Price = price, Description = purpose + "\n" + equipment };
        for (int day = 1; day <= 7; day++)
        {
            foreach (int hour in new[] { 16, 17, 18, 19, 20 })
            {
                var start = DateTime.Today.AddDays(day).AddHours(hour);
                room.TimeSlots.Add(new TimeSlot { StartDateTime = start, EndDateTime = start.AddHours(1) });
            }
        }
        db.Services.Add(room);
    }

    private static async Task CreateAccount(UserManager<ApplicationUser> users, string email, string password, string role)
    {
        if (await users.FindByEmailAsync(email) != null) return;
        var user = new ApplicationUser { UserName = email, Email = email };
        Check(await users.CreateAsync(user, password));
        Check(await users.AddToRoleAsync(user, role));
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Code)));
    }
}
