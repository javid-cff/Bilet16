using FitnessMVC.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitnessMVC.Configurations
{
    public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(t => t.FullName).IsRequired().HasMaxLength(50);
            builder.Property(t => t.Specialty).IsRequired().HasMaxLength(100);
            builder.Property(t => t.Description).IsRequired(false).HasMaxLength(500);
            builder.Property(t => t.ImagePath).IsRequired();
        }
    }
}
