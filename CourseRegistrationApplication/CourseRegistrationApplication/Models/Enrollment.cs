using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace CourseRegistrationApplication.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int CourseId { get; set; }

        [Required]
        public DateTime EnrollDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public IdentityUser? User { get; set; }
        public Course? Course { get; set; }
    }
}
