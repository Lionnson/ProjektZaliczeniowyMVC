using System.ComponentModel.DataAnnotations;

namespace ProbaStudio.Models;

public class Service
{
    public int Id { get; set; }
    [MaxLength(80)]
    public string Name { get; set; } = "";
    [MaxLength(800)]
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
    public List<TimeSlot> TimeSlots { get; set; } = [];
    public List<Reservation> Reservations { get; set; } = [];
}
