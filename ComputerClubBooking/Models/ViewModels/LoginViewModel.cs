using System.ComponentModel.DataAnnotations;

namespace ComputerClubBooking.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Поле 'Email' обязательно")]
    [EmailAddress(ErrorMessage = "Некорректный формат email")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле 'Пароль' обязательно")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Запомнить меня")]
    public bool RememberMe { get; set; }
}
