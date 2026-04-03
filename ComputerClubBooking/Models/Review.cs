using System.ComponentModel.DataAnnotations;

namespace ComputerClubBooking.Models;

public class Review
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Пользователь")]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    [Required(ErrorMessage = "Поле 'Клуб' обязательно")]
    [Display(Name = "Клуб")]
    public int ClubId { get; set; }
    public Club? Club { get; set; }

    [Required(ErrorMessage = "Поле 'Оценка' обязательно")]
    [Display(Name = "Оценка")]
    [Range(1, 5, ErrorMessage = "Оценка должна быть от 1 до 5")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Поле 'Комментарий' обязательно")]
    [Display(Name = "Комментарий")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Комментарий должен содержать от 10 до 1000 символов")]
    public string Comment { get; set; } = string.Empty;

    [Display(Name = "Дата создания")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Одобрен")]
    public bool IsApproved { get; set; } = false;
}
