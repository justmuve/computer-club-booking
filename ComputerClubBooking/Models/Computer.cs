using System.ComponentModel.DataAnnotations;

namespace ComputerClubBooking.Models;

public class Computer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Поле 'Клуб' обязательно")]
    [Display(Name = "Клуб")]
    public int ClubId { get; set; }
    public Club? Club { get; set; }

    [Required(ErrorMessage = "Поле 'Номер места' обязательно")]
    [Display(Name = "Номер места")]
    [Range(1, 999, ErrorMessage = "Номер должен быть от 1 до 999")]
    public int Number { get; set; }

    [Required(ErrorMessage = "Поле 'Название' обязательно")]
    [Display(Name = "Название")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Тип компьютера")]
    public ComputerType ComputerType { get; set; } = ComputerType.Standard;

    [Display(Name = "Описание конфигурации")]
    [StringLength(500)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Поле 'Цена в час' обязательно")]
    [Display(Name = "Цена в час (руб.)")]
    [Range(0.01, 10000, ErrorMessage = "Цена должна быть больше 0")]
    [DataType(DataType.Currency)]
    public decimal HourlyRate { get; set; }

    [Display(Name = "Доступен")]
    public bool IsAvailable { get; set; } = true;

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
