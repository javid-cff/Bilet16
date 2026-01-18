using System.Threading.Tasks;
using FitnessMVC.Contexts;
using FitnessMVC.Models;
using FitnessMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [AutoValidateAntiforgeryToken]
    public class TrainerController(FitnessDbContext _context, IWebHostEnvironment _webHostEnvironment) : Controller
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

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(TrainerVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            if (vm.Image == null)
            {
                ModelState.AddModelError("Image", "Image can not be empty! Please Choose an image!");
                return View(vm);
            }

            string wwwRootPath = _webHostEnvironment.WebRootPath;
            string fileName = Guid.NewGuid().ToString() + "_" + vm.Image.FileName;
            string path = Path.Combine(wwwRootPath, "assets", "images", fileName);

            using (var fileStream = new FileStream(path, FileMode.Create))
            {
                await vm.Image.CopyToAsync(fileStream);
            }

            Trainer trainer = new Trainer()
            {
                FullName = vm.FullName,
                Specialty = vm.Specialty,
                Description = vm.Description,
                ImagePath = fileName
            };

            await _context.Trainers.AddAsync(trainer);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var trainers = _context.Trainers.Find(id);

            if (trainers == null)
                return NotFound();

            if (trainers.ImagePath != null)
            {
                string folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "assets", "images");
                string fullPath = Path.Combine(folderPath, trainers.ImagePath);

                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }

            }

            _context.Trainers.Remove(trainers);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var trainers = await _context.Trainers.FindAsync(id);

            if (trainers == null)
                return NotFound();

            TrainerVM vm = new TrainerVM()
            {
                Id = trainers.Id,
                FullName = trainers.FullName,
                Specialty = trainers.Specialty,
                Description = trainers.Description,
                ImagePath = trainers.ImagePath
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Update(TrainerVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var existTrainers = await _context.Trainers.FindAsync(vm.Id);

            if (existTrainers == null)
                return NotFound();

            if (vm.Image != null)
            {
                if (!string.IsNullOrEmpty(existTrainers.ImagePath))
                {
                    string oldPath = Path.Combine(_webHostEnvironment.WebRootPath, "assets", "images", existTrainers.ImagePath);

                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                string newFileName = Guid.NewGuid().ToString() + "_" + vm.Image.FileName;
                string newPath = Path.Combine(_webHostEnvironment.WebRootPath, "assets", "images", newFileName);

                using (var fileStream = new FileStream(newPath, FileMode.Create))
                {
                    await vm.Image.CopyToAsync(fileStream);
                }

                existTrainers.ImagePath = newFileName;
            }

            existTrainers.FullName = vm.FullName;
            existTrainers.Specialty = vm.Specialty;
            existTrainers.Description = vm.Description;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
