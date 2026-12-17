using System.ComponentModel.DataAnnotations;

namespace ProbaStudio.Models;

public class Reservation
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser User { get; set; } = null!;
    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;
    public int TimeSlotId { get; set; }
    public TimeSlot TimeSlot { get; set; } = null!;
    [MaxLength(100)]
    public string CustomerName { get; set; } = "";
    [MaxLength(25)]
    public string PhoneNumber { get; set; } = "";
    [MaxLength(500)]
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public ReservationStatus Status { get; set; }

    public bool IsActive => (Status is ReservationStatus.Pending or ReservationStatus.Approved)
                            && TimeSlot.StartDateTime > DateTime.Now;
}
