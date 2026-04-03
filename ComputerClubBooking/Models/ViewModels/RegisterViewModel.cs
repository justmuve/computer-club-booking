using System.ComponentModel.DataAnnotations;

namespace ComputerClubBooking.Models.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Поле 'Имя' обязательно")]
    [Display(Name = "Имя")]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле 'Фамилия' обязательно")]
    [Display(Name = "Фамилия")]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле 'Email' обязательно")]
    [EmailAddress(ErrorMessage = "Некорректный формат email")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле 'Телефон' обязательно")]
    [Phone(ErrorMessage = "Некорректный формат телефона")]
    [Display(Name = "Телефон")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Display(Name = "Дата рождения")]
    [DataType(DataType.Date)]
    public DateOnly? DateOfBirth { get; set; }

    [Required(ErrorMessage = "Поле 'Город' обязательно")]
    [Display(Name = "Город")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле 'Пароль' обязательно")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Подтверждение пароля обязательно")]
    [DataType(DataType.Password)]
    [Display(Name = "Подтверждение пароля")]
    [Compare("Password", ErrorMessage = "Пароли не совпадают")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
