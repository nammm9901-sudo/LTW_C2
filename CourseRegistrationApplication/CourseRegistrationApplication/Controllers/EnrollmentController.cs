using System;
using System.Linq;
using System.Threading.Tasks;
using CourseRegistrationApplication.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CourseRegistrationApplication.Controllers
{
    [Authorize(Roles = "STUDENT")]
    public class EnrollmentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EnrollmentController(AppDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Enrollment/MyCourses or /enroll/my-courses
        [HttpGet]
        [Route("enroll/my-courses")]
        [Route("Enrollment/MyCourses")]
        public async Task<IActionResult> MyCourses()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            var enrolledCourses = await _context.Enrollments
                .Include(e => e.Course)
                .ThenInclude(c => c!.Category)
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.EnrollDate)
                .Select(e => e.Course)
                .ToListAsync();

            return View(enrolledCourses);
        }

        // POST: /Enrollment/Enroll or /enroll/add
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("enroll/add")]
        [Route("Enrollment/Enroll")]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            // Check if course exists
            var courseExists = await _context.Courses.AnyAsync(c => c.Id == courseId);
            if (!courseExists)
            {
                TempData["ErrorMessage"] = "Course not found.";
                return RedirectToAction("Index", "Home");
            }

            // Prevent double enrollment (BR06)
            var alreadyEnrolled = await _context.Enrollments
                .AnyAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (alreadyEnrolled)
            {
                TempData["ErrorMessage"] = "You are already enrolled in this course.";
                return RedirectToAction("MyCourses");
            }

            var enrollment = new Enrollment
            {
                UserId = userId,
                CourseId = courseId,
                EnrollDate = DateTime.UtcNow
            };

            try
            {
                _context.Enrollments.Add(enrollment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Successfully enrolled in the course!";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to enroll in the course. Please try again.";
            }

            return RedirectToAction("MyCourses");
        }

        // POST: /Enrollment/Cancel or /enroll/cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("enroll/cancel")]
        [Route("Enrollment/Cancel")]
        public async Task<IActionResult> Cancel(int courseId)
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            // Find the enrollment record (BR07: can only cancel own enrollment)
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.UserId == userId && e.CourseId == courseId);

            if (enrollment == null)
            {
                TempData["ErrorMessage"] = "Enrollment record not found.";
                return RedirectToAction("Index", "Home");
            }

            try
            {
                _context.Enrollments.Remove(enrollment);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Successfully cancelled enrollment.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Failed to cancel enrollment. Please try again.";
            }

            // Get referer to redirect back to same page (Home or MyCourses)
            string referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer) && referer.Contains("my-courses", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("MyCourses");
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
