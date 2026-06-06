using System.ComponentModel.DataAnnotations;

namespace CourseRegistrationApplication.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course name is required.")]
        [StringLength(200, ErrorMessage = "Course name cannot exceed 200 characters.")]
        public string Name { get; set; } = string.Empty;

        [AllowedExtensions(new string[] { ".jpg", ".jpeg", ".png" }, ErrorMessage = "Image must be a .jpg, .jpeg, or .png file.")]
        public string? Image { get; set; }

        [Required(ErrorMessage = "Credits are required.")]
        [Range(1, 10, ErrorMessage = "Credits must be between 1 and 10.")]
        public int Credits { get; set; }

        [Required(ErrorMessage = "Lecturer is required.")]
        [StringLength(100, ErrorMessage = "Lecturer name cannot exceed 100 characters.")]
        public string Lecturer { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
