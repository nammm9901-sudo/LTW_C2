using System.Diagnostics;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseRegistrationApplication.Models;
using Microsoft.AspNetCore.Identity;

namespace CourseRegistrationApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<HomeController> _logger;

        public HomeController(AppDbContext context, UserManager<IdentityUser> userManager, ILogger<HomeController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // GET: /Home/Index or /courses
        [HttpGet]
        [Route("")]
        [Route("Home")]
        [Route("Home/Index")]
        [Route("courses")]
        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            if (page < 1) page = 1;
            int pageSize = 5;

            var coursesQuery = _context.Courses.Include(c => c.Category).AsQueryable();

            // Perform filtering by Course Name if search keyword is provided (Requirement 8)
            if (!string.IsNullOrEmpty(search))
            {
                coursesQuery = coursesQuery.Where(c => c.Name.ToLower().Contains(search.ToLower()));
            }

            int totalItems = await coursesQuery.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            if (totalPages < 1) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var courses = await coursesQuery
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var enrolledCourseIds = new HashSet<int>();
            
            // If the user is logged in, find their enrolled courses
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = _userManager.GetUserId(User);
                if (userId != null && User.IsInRole("STUDENT"))
                {
                    var enrollments = await _context.Enrollments
                        .Where(e => e.UserId == userId)
                        .Select(e => e.CourseId)
                        .ToListAsync();
                    enrolledCourseIds = new HashSet<int>(enrollments);
                }
            }

            var model = new CourseListViewModel
            {
                Courses = courses,
                Categories = await _context.Categories.ToListAsync(),
                EnrolledCourseIds = enrolledCourseIds,
                SearchTerm = search,
                CurrentPage = page,
                TotalPages = totalPages,
                TotalItems = totalItems
            };

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
