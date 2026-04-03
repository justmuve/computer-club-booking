using System.ComponentModel.DataAnnotations;

namespace ComputerClubBooking.Models.ViewModels;

public class ProfileViewModel
{
    [Required(ErrorMessage = "Поле 'Имя' обязательно")]
    [Display(Name = "Имя")]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле 'Фамилия' обязательно")]
    [Display(Name = "Фамилия")]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "Телефон")]
    [Phone(ErrorMessage = "Некорректный формат телефона")]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Дата рождения")]
    [DataType(DataType.Date)]
    public DateOnly? DateOfBirth { get; set; }

    [Display(Name = "Город")]
    [StringLength(100)]
    public string? City { get; set; }

    [Display(Name = "Email")]
    public string? Email { get; set; }
}
