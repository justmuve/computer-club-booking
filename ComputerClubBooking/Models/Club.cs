using System.ComponentModel.DataAnnotations;

namespace ComputerClubBooking.Models;

public class Club
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Поле 'Название' обязательно для заполнения")]
    [Display(Name = "Название")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле 'Адрес' обязательно для заполнения")]
    [Display(Name = "Адрес")]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле 'Город' обязательно для заполнения")]
    [Display(Name = "Город")]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Display(Name = "Телефон")]
    [Phone(ErrorMessage = "Некорректный формат телефона")]
    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Некорректный формат email")]
    [StringLength(100)]
    public string? Email { get; set; }

    [Display(Name = "Описание")]
    [StringLength(1000)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Поле 'Время открытия' обязательно")]
    [Display(Name = "Время открытия")]
    public TimeOnly OpenTime { get; set; } = new TimeOnly(9, 0);

    [Required(ErrorMessage = "Поле 'Время закрытия' обязательно")]
    [Display(Name = "Время закрытия")]
    public TimeOnly CloseTime { get; set; } = new TimeOnly(23, 0);

    [Display(Name = "Активен")]
    public bool IsActive { get; set; } = true;

    public ICollection<Computer> Computers { get; set; } = new List<Computer>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
