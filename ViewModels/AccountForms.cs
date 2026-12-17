using System.ComponentModel.DataAnnotations;

namespace ProbaStudio.ViewModels;

public class LoginForm
{
    [Display(Name = "Adres e-mail"), Required(ErrorMessage = "Podaj adres e-mail.")]
    [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail.")]
    [MaxLength(254, ErrorMessage = "Adres może mieć do 254 znaków.")]
    public string Email { get; set; } = "";

    [Display(Name = "Hasło"), Required(ErrorMessage = "Podaj hasło."), DataType(DataType.Password)]
    [MaxLength(128, ErrorMessage = "Hasło może mieć do 128 znaków.")]
    public string Password { get; set; } = "";

    public string? ReturnUrl { get; set; }
}

public class RegisterForm : LoginForm
{
    [Display(Name = "Powtórz hasło"), Required(ErrorMessage = "Powtórz hasło."), DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Hasła muszą być takie same.")]
    public string ConfirmPassword { get; set; } = "";
}
