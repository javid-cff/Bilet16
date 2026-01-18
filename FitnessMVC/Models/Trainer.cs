namespace FitnessMVC.Models
{
    public class Trainer : BaseEntity
    {
        public string FullName { get; set; } = null!;
        public string Specialty { get; set; } = null!;
        public string? Description { get; set; }
        public string ImagePath { get; set; } = null!;
    }
}
