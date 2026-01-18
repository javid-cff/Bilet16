using System.ComponentModel.DataAnnotations;

namespace FitnessMVC.ViewModels
{
    public class TrainerVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Fullname can not be empty!")]
        [MaxLength(50)]
        [MinLength(3)]
        public string FullName { get; set; } = null!;
        [Required(ErrorMessage = "Speciality can not be empty!")]
        [MaxLength(100)]
        [MinLength(3)]
        public string Specialty { get; set; } = null!;
        [MaxLength(500)]
        [MinLength(15)]
        public string? Description { get; set; }
        public string? ImagePath { get; set; }
        [Required(ErrorMessage = "Image can not be empty!")]
        public IFormFile Image { get; set; } = null!;
    }
}
