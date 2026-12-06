
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserRegistrationMVC.Data;
using UserRegistrationMVC.Models;

namespace UserRegistrationMVC.Controllers
{
    [Authorize]
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public StudentsController(
            AppDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // Іздеу және пагинация
        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchString, int pageNumber = 1)
        {
            var query = _context.Students.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                query = query.Where(s =>
                    s.FirstName.Contains(searchString) ||
                    s.LastName.Contains(searchString) ||
                    s.Specialty.Contains(searchString));
            }

            const int pageSize = 5;

            var totalCount = await query.CountAsync();

            var totalPages = Math.Max(1,
                (int)Math.Ceiling(totalCount / (double)pageSize));

            pageNumber = Math.Clamp(pageNumber, 1, totalPages);

            var students = await query
                .OrderBy(s => s.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var model = new StudentsIndexViewModel
            {
                Students = students,
                SearchString = searchString,
                PageNumber = pageNumber,
                TotalPages = totalPages,
                TotalCount = totalCount
            };

            return View(model);
        }

        // Студент қосу формасы
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // Студентті сақтау
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(
            [Bind("FirstName,LastName,Specialty,Email")]
            Student student, IFormFile? file)
        {
            const long maxSize = 2 * 1024 * 1024;

            string? extension = null;

            if (file != null)
            {
                extension = Path.GetExtension(file.FileName)
                    .ToLowerInvariant();

                string[] allowedExtensions =
                    { ".jpg", ".jpeg", ".png" };

                if (file.Length == 0)
                {
                    ModelState.AddModelError("file",
                        "Бос файл жүктеуге болмайды.");
                }
                else if (file.Length > maxSize)
                {
                    ModelState.AddModelError("file",
                        "Файл өлшемі 2 МБ-тан аспауы керек.");
                }
                else if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("file",
                        "Тек JPG, JPEG және PNG файлдары қабылданады.");
                }
                else if (
                    (extension == ".png" &&
                     file.ContentType != "image/png") ||
                    (extension != ".png" &&
                     file.ContentType != "image/jpeg"))
                {
                    ModelState.AddModelError("file",
                        "Файлдың мазмұн түрі дұрыс емес.");
                }
                else if (!await IsValidImageAsync(file, extension))
                {
                    ModelState.AddModelError("file",
                        "Файл жарамды JPEG немесе PNG суреті емес.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(student);
            }

            string? savedPath = null;

            try
            {
                if (file != null)
                {
                    var uploadsFolder = Path.Combine(
                        _environment.WebRootPath, "uploads");

                    Directory.CreateDirectory(uploadsFolder);

                    var fileName =
                        Guid.NewGuid().ToString("N") + extension;

                    savedPath = Path.Combine(
                        uploadsFolder, fileName);

                    using (var stream = new FileStream(
                        savedPath, FileMode.CreateNew))
                    {
                        await file.CopyToAsync(stream);
                    }

                    student.ProfileImagePath =
                        "/uploads/" + fileName;
                }

                _context.Students.Add(student);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is UnauthorizedAccessException ||
                ex is DbUpdateException)
            {
                if (savedPath != null &&
                    System.IO.File.Exists(savedPath))
                {
                    System.IO.File.Delete(savedPath);
                }

                student.ProfileImagePath = null;

                ModelState.AddModelError("",
                    "Студентті сақтау кезінде қате пайда болды.");

                return View(student);
            }

            TempData["Success"] =
                "Студент сәтті қосылды!";

            return RedirectToAction(nameof(Index));
        }

        // Суреттің бастапқы байттарын тексеру
        private static async Task<bool> IsValidImageAsync(
            IFormFile file, string extension)
        {
            byte[] header = new byte[8];

            using var stream = file.OpenReadStream();

            int bytesRead = await stream.ReadAtLeastAsync(
                header, header.Length, false);

            if (extension == ".png")
            {
                byte[] pngSignature =
                {
                    0x89, 0x50, 0x4E, 0x47,
                    0x0D, 0x0A, 0x1A, 0x0A
                };

                return bytesRead >= 8 &&
                    header.SequenceEqual(pngSignature);
            }

            if (extension == ".jpg" ||
                extension == ".jpeg")
            {
                return bytesRead >= 3 &&
                    header[0] == 0xFF &&
                    header[1] == 0xD8 &&
                    header[2] == 0xFF;
            }

            return false;
        }

        // Студентті өшіру — тек Admin
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Студент сәтті өшірілді!";

            return RedirectToAction(nameof(Index));
        }
    }
}
