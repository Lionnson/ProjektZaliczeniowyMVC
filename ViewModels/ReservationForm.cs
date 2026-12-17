using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using ProbaStudio.Models;

namespace ProbaStudio.ViewModels;

public class ReservationForm
{
    [BindNever, ValidateNever]
    public Service Room { get; set; } = null!;
    [BindNever]
    public List<TimeSlot> Slots { get; set; } = [];

    [Display(Name = "Data"), Required(ErrorMessage = "Wybierz datę.")]
    public DateOnly? Date { get; set; }

    [Display(Name = "Godzina rozpoczęcia"), Required(ErrorMessage = "Wybierz godzinę.")]
    public int? TimeSlotId { get; set; }

    [Display(Name = "Imię i nazwisko"), Required(ErrorMessage = "Podaj imię i nazwisko.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Podaj od 3 do 100 znaków.")]
    [RegularExpression(@"[\p{L}][\p{L}.'’\-]*([ ]+[\p{L}][\p{L}.'’\-]*)+", ErrorMessage = "Podaj imię i nazwisko oddzielone spacją.")]
    public string CustomerName { get; set; } = "";

    [Display(Name = "Numer telefonu"), Required(ErrorMessage = "Podaj numer telefonu.")]
    [MaxLength(25, ErrorMessage = "Numer może mieć do 25 znaków.")]
    [RegularExpression(@"\+?[0-9](?:[ -]?[0-9]){8,14}", ErrorMessage = "Wpisz od 9 do 15 cyfr, np. 501 234 567.")]
    public string PhoneNumber { get; set; } = "";

    [Display(Name = "Uwagi (opcjonalnie)"), MaxLength(500, ErrorMessage = "Uwagi mogą mieć do 500 znaków.")]
    public string? Notes { get; set; }
}
