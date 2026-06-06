using System.Collections.Generic;
using CourseRegistrationApplication.Models;

namespace CourseRegistrationApplication.Models
{
    public class CourseListViewModel
    {
        public IEnumerable<Course> Courses { get; set; } = new List<Course>();
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
        public HashSet<int> EnrolledCourseIds { get; set; } = new HashSet<int>();
        public string? SearchTerm { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
    }
}
