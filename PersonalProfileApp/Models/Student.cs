using System.ComponentModel.DataAnnotations;

namespace PersonalProfileApp.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Аты міндетті")]
    [StringLength(100)]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегі міндетті")]
    [StringLength(100)]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандық міндетті")]
    [StringLength(200)]
    [Display(Name = "Мамандық")]
    public string Specialty { get; set; } = string.Empty;

    [Display(Name = "Аватар")]
    public string? ProfileImagePath { get; set; }
}
