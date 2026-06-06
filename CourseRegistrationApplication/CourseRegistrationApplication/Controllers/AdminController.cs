using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CourseRegistrationApplication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistrationApplication.Controllers
{
    [Authorize(Roles = "ADMIN,Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminController(AppDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: /Admin/Dashboard (Requirement 10)
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var totalCourses = await _context.Courses.CountAsync();
            var totalEnrollments = await _context.Enrollments.CountAsync();
            
            // Get count of students
            var students = await _userManager.GetUsersInRoleAsync("STUDENT");
            var totalStudents = students.Count;

            var model = new AdminDashboardViewModel
            {
                TotalCourses = totalCourses,
                TotalStudents = totalStudents,
                TotalEnrollments = totalEnrollments
            };

            return View(model);
        }

        // GET: /Admin/Index or /Admin (Requirement 2)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses.Include(c => c.Category).OrderBy(c => c.Id).ToListAsync();
            return View(courses);
        }

        // GET: /Admin/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            return View();
        }

        // POST: /Admin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course, IFormFile? imageFile)
        {
            if (imageFile != null)
            {
                var extension = Path.GetExtension(imageFile.FileName).ToLower();
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                
                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("Image", "Only .jpg, .jpeg, and .png images are allowed.");
                }
                else
                {
                    // Generate unique filename and save to wwwroot/images
                    var fileName = Guid.NewGuid().ToString() + extension;
                    var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }
                    
                    var filePath = Path.Combine(uploadDir, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }
                    
                    course.Image = fileName;
                }
            }

            if (ModelState.IsValid)
            {
                _context.Add(course);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Course created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", course.CategoryId);
            return View(course);
        }

        // GET: /Admin/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", course.CategoryId);
            return View(course);
        }

        // POST: /Admin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course, IFormFile? imageFile, string? existingImage)
        {
            if (id != course.Id)
            {
                return NotFound();
            }

            course.Image = existingImage; // Retain old image path if not replaced

            if (imageFile != null)
            {
                var extension = Path.GetExtension(imageFile.FileName).ToLower();
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                
                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("Image", "Only .jpg, .jpeg, and .png images are allowed.");
                }
                else
                {
                    // Delete old image file if it exists
                    if (!string.IsNullOrEmpty(existingImage))
                    {
                        var oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", existingImage);
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }

                    // Save new image
                    var fileName = Guid.NewGuid().ToString() + extension;
                    var uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "images");
                    if (!Directory.Exists(uploadDir))
                    {
                        Directory.CreateDirectory(uploadDir);
                    }
                    
                    var filePath = Path.Combine(uploadDir, fileName);
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(fileStream);
                    }
                    
                    course.Image = fileName;
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(course);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Course updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await CourseExists(course.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", course.CategoryId);
            return View(course);
        }

        // POST: /Admin/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                TempData["ErrorMessage"] = "Course not found.";
                return RedirectToAction(nameof(Index));
            }

            // Enforce BR12: Cannot delete a course while students are enrolled
            var hasEnrollments = await _context.Enrollments.AnyAsync(e => e.CourseId == id);
            if (hasEnrollments)
            {
                TempData["ErrorMessage"] = $"Cannot delete course '{course.Name}' because students are currently enrolled in it.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Delete image file if it exists
                if (!string.IsNullOrEmpty(course.Image))
                {
                    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", course.Image);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Course deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> CourseExists(int id)
        {
            return await _context.Courses.AnyAsync(e => e.Id == id);
        }
    }
}
