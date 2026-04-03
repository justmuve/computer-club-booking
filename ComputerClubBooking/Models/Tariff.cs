using System.ComponentModel.DataAnnotations;

namespace ComputerClubBooking.Models;

public class Tariff
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Поле 'Название' обязательно")]
    [Display(Name = "Название")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Описание")]
    [StringLength(500)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Поле 'Цена в час' обязательно")]
    [Display(Name = "Цена в час (руб.)")]
    [Range(0.01, 10000, ErrorMessage = "Цена должна быть больше 0")]
    [DataType(DataType.Currency)]
    public decimal HourlyRate { get; set; }

    [Display(Name = "Тип тарифа")]
    public TariffType TariffType { get; set; } = TariffType.Day;

    [Display(Name = "Минимальное время (ч.)")]
    [Range(1, 24)]
    public int MinHours { get; set; } = 1;

    [Display(Name = "Максимальное время (ч.)")]
    [Range(1, 24)]
    public int MaxHours { get; set; } = 12;

    [Display(Name = "Активен")]
    public bool IsActive { get; set; } = true;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
