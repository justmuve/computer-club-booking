using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ComputerClubBooking.Models.ViewModels;

public class BookingCreateViewModel
{
    [Required(ErrorMessage = "Поле 'Клуб' обязательно")]
    [Display(Name = "Клуб")]
    public int ClubId { get; set; }

    [Required(ErrorMessage = "Поле 'Компьютер' обязательно")]
    [Display(Name = "Компьютер")]
    public int ComputerId { get; set; }

    [Required(ErrorMessage = "Поле 'Тариф' обязательно")]
    [Display(Name = "Тариф")]
    public int TariffId { get; set; }

    [Required(ErrorMessage = "Поле 'Дата и время начала' обязательно")]
    [Display(Name = "Начало")]
    [DataType(DataType.DateTime)]
    public DateTime StartTime { get; set; } = DateTime.Now.AddHours(1);

    [Required(ErrorMessage = "Поле 'Дата и время окончания' обязательно")]
    [Display(Name = "Окончание")]
    [DataType(DataType.DateTime)]
    public DateTime EndTime { get; set; } = DateTime.Now.AddHours(3);

    [Display(Name = "Примечания")]
    [StringLength(500)]
    public string? Notes { get; set; }

    public SelectList? Clubs { get; set; }
    public SelectList? Computers { get; set; }
    public SelectList? Tariffs { get; set; }
}
