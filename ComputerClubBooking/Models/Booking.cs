using System.ComponentModel.DataAnnotations;

namespace ComputerClubBooking.Models;

public class Booking
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Пользователь")]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [Required(ErrorMessage = "Поле 'Компьютер' обязательно")]
    [Display(Name = "Компьютер")]
    public int ComputerId { get; set; }
    public Computer? Computer { get; set; }

    [Required(ErrorMessage = "Поле 'Тариф' обязательно")]
    [Display(Name = "Тариф")]
    public int TariffId { get; set; }
    public Tariff? Tariff { get; set; }

    [Required(ErrorMessage = "Поле 'Дата и время начала' обязательно")]
    [Display(Name = "Начало")]
    [DataType(DataType.DateTime)]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "Поле 'Дата и время окончания' обязательно")]
    [Display(Name = "Окончание")]
    [DataType(DataType.DateTime)]
    public DateTime EndTime { get; set; }

    [Display(Name = "Итоговая стоимость (руб.)")]
    [DataType(DataType.Currency)]
    public decimal TotalCost { get; set; }

    [Display(Name = "Статус")]
    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    [Display(Name = "Примечания")]
    [StringLength(500)]
    public string? Notes { get; set; }

    [Display(Name = "Дата создания")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Продолжительность (ч.)")]
    public double DurationHours => (EndTime - StartTime).TotalHours;
}
