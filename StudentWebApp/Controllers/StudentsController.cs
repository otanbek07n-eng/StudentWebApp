using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentWebApp.Data;
using StudentWebApp.Models;
using StudentWebApp.ViewModels;

namespace StudentWebApp.Controllers
{
    [Authorize]
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public StudentsController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index(
            string? searchString,
            int pageNumber = 1)
        {
            const int pageSize = 5;

            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            IQueryable<Student> query =
                _context.Students.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                query = query.Where(student =>
                    student.FirstName.Contains(searchString) ||
                    student.LastName.Contains(searchString) ||
                    student.Specialty.Contains(searchString));
            }

            var totalCount = await query.CountAsync();
            var totalPages =
                (int)Math.Ceiling(totalCount / (double)pageSize);

            if (totalPages > 0 && pageNumber > totalPages)
            {
                pageNumber = totalPages;
            }

            var students = await query
                .OrderBy(student => student.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var viewModel = new StudentIndexViewModel
            {
                Students = students,
                SearchString = searchString,
                PageNumber = pageNumber,
                TotalPages = totalPages
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(item => item.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,FirstName,LastName,Specialty")] Student student,
            IFormFile? profileImage)
        {
            const long maxFileSize = 2 * 1024 * 1024;
            string? extension = null;

            if (profileImage != null && profileImage.Length > 0)
            {
                extension = Path.GetExtension(profileImage.FileName)
                    .ToLowerInvariant();

                var allowedTypes = new Dictionary<string, string>
                {
                    { ".jpg", "image/jpeg" },
                    { ".jpeg", "image/jpeg" },
                    { ".png", "image/png" }
                };

                if (profileImage.Length > maxFileSize)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Суреттің көлемі 2 МБ-тан аспауы керек.");
                }
                else if (!allowedTypes.TryGetValue(
                             extension,
                             out var expectedContentType))
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Тек JPG, JPEG немесе PNG суретін жүктеуге болады.");
                }
                else if (profileImage.ContentType != expectedContentType)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Файлдың мазмұны сурет түріне сәйкес емес.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(student);
            }

            if (profileImage != null && profileImage.Length > 0)
            {
                var uploadsFolder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads");

                Directory.CreateDirectory(uploadsFolder);

                var newFileName = $"{Guid.NewGuid():N}{extension}";
                var fullPath = Path.Combine(uploadsFolder, newFileName);

                await using (var fileStream = new FileStream(
                    fullPath,
                    FileMode.Create))
                {
                    await profileImage.CopyToAsync(fileStream);
                }

                student.ProfileImagePath = $"/uploads/{newFileName}";
            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int? id,
            [Bind("Id,FirstName,LastName,Specialty")] Student student)
        {
            if (id != student.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(student);
            }

            try
            {
                _context.Update(student);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StudentExists(student.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(item => item.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int? id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(student => student.Id == id);
        }
    }
}