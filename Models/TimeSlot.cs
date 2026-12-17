namespace ProbaStudio.Models;

public class TimeSlot
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public List<Reservation> Reservations { get; set; } = [];
}
