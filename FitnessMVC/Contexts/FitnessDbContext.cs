using FitnessMVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FitnessMVC.Contexts
{
    public class FitnessDbContext : IdentityDbContext<AppUser>
    {
        public FitnessDbContext(DbContextOptions<FitnessDbContext> options) : base(options)
        {
        }
        public DbSet<Trainer> Trainers { get; set; }
    }
}
