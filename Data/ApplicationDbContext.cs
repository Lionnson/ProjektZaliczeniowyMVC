using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProbaStudio.Models;

namespace ProbaStudio.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Service> Services => Set<Service>();
    public DbSet<TimeSlot> TimeSlots => Set<TimeSlot>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Service>().Property(s => s.Price).HasPrecision(10, 2);
        var slots = builder.Entity<TimeSlot>();
        slots.HasOne(t => t.Service).WithMany(s => s.TimeSlots).HasForeignKey(t => t.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
        slots.HasIndex(t => new { t.ServiceId, t.StartDateTime }).IsUnique();

        var bookings = builder.Entity<Reservation>();
        bookings.HasOne(r => r.Service).WithMany(s => s.Reservations).HasForeignKey(r => r.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
        bookings.HasOne(r => r.TimeSlot).WithMany(t => t.Reservations).HasForeignKey(r => r.TimeSlotId)
            .OnDelete(DeleteBehavior.Restrict);
        bookings.HasOne(r => r.User).WithMany().HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Tylko oczekujące i zatwierdzone rezerwacje zajmują termin.
        bookings.HasIndex(r => r.TimeSlotId).IsUnique()
            .HasFilter($"Status IN ({(int)ReservationStatus.Pending}, {(int)ReservationStatus.Approved})");
        bookings.Property(r => r.Status).IsConcurrencyToken();
        bookings.Property(r => r.TimeSlotId).IsConcurrencyToken();
    }
}
