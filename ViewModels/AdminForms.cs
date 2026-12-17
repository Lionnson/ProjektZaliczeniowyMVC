using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using ProbaStudio.Models;

namespace ProbaStudio.ViewModels;

public class ServiceForm
{
    [Display(Name = "Nazwa sali"), Required(ErrorMessage = "Podaj nazwę sali.")]
    [MaxLength(80, ErrorMessage = "Nazwa może mieć do 80 znaków.")]
    public string Name { get; set; } = "";

    [Display(Name = "Opis"), Required(ErrorMessage = "Opisz przeznaczenie sali.")]
    [MaxLength(250, ErrorMessage = "Opis może mieć do 250 znaków.")]
    public string Description { get; set; } = "";

    [Display(Name = "Wyposażenie"), Required(ErrorMessage = "Wymień wyposażenie sali.")]
    [MaxLength(500, ErrorMessage = "Lista może mieć do 500 znaków.")]
    public string Equipment { get; set; } = "";

    [Display(Name = "Cena za godzinę (zł)"), Required(ErrorMessage = "Podaj cenę.")]
    [Range(typeof(decimal), "0.01", "99999.99", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Podaj cenę od 0,01 do 99 999,99 zł.")]
    public decimal? Price { get; set; }

    [Display(Name = "Sala aktywna")]
    public bool IsActive { get; set; } = true;
}

public class TimeSlotForm
{
    [BindNever]
    public List<Service> Rooms { get; set; } = [];

    [Display(Name = "Sala"), Required(ErrorMessage = "Wybierz salę.")]
    public int? ServiceId { get; set; }

    [Display(Name = "Data"), Required(ErrorMessage = "Wybierz datę.")]
    public DateOnly? Date { get; set; }

    [Display(Name = "Godzina rozpoczęcia"), Required(ErrorMessage = "Podaj godzinę.")]
    public TimeOnly? Time { get; set; }
}

public record Dashboard(int Rooms, int Pending, int Approved, int Total, List<Reservation> Recent);
