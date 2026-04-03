using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ComputerClubBooking.Models;

public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Поле 'Имя' обязательно для заполнения")]
    [Display(Name = "Имя")]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Поле 'Фамилия' обязательно для заполнения")]
    [Display(Name = "Фамилия")]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "Дата рождения")]
    [DataType(DataType.Date)]
    public DateOnly? DateOfBirth { get; set; }

    [Display(Name = "Город")]
    [StringLength(100)]
    public string? City { get; set; }

    [Display(Name = "Полное имя")]
    public string FullName => $"{LastName} {FirstName}";

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
