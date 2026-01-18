using System.Diagnostics;
using System.Threading.Tasks;
using FitnessMVC.Contexts;
using FitnessMVC.Models;
using FitnessMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessMVC.Controllers
{
    public class HomeController(ILogger<HomeController> _logger, FitnessDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var trainers = await _context.Trainers.Select(t => new TrainerVM
            {
                Id = t.Id,
                FullName = t.FullName,
                Specialty = t.Specialty,
                Description = t.Description,
                ImagePath = t.ImagePath
            }).ToListAsync();

            return View(trainers);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
