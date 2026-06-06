using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CourseRegistrationApplication.Models
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var context = serviceProvider.GetRequiredService<AppDbContext>();
            // Ensure database is created and schema exists
            await context.Database.MigrateAsync();

            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // 1. Seed Roles
            string[] roleNames = { "ADMIN", "STUDENT" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Seed Admin account
            var adminEmail = "admin@course.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "ADMIN");
                }
            }

            // 3. Seed Student account
            var studentEmail = "student@course.com";
            var studentUser = await userManager.FindByEmailAsync(studentEmail);
            if (studentUser == null)
            {
                studentUser = new IdentityUser
                {
                    UserName = studentEmail,
                    Email = studentEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(studentUser, "Student123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(studentUser, "STUDENT");
                }
            }

            // 4. Seed Categories and Courses
            if (!await context.Categories.AnyAsync())
            {
                var itCat = new Category { Name = "Information Technology" };
                var bizCat = new Category { Name = "Business Administration" };
                var langCat = new Category { Name = "Foreign Languages" };

                context.Categories.AddRange(itCat, bizCat, langCat);
                await context.SaveChangesAsync();

                var courses = new List<Course>
                {
                    new Course
                    {
                        Name = "Web Development with ASP.NET Core",
                        Credits = 4,
                        Lecturer = "Dr. John Doe",
                        Image = "webdev.jpg",
                        Category = itCat
                    },
                    new Course
                    {
                        Name = "Introduction to Artificial Intelligence",
                        Credits = 4,
                        Lecturer = "Dr. Alice Smith",
                        Image = "ai.jpg",
                        Category = itCat
                    },
                    new Course
                    {
                        Name = "Database Management Systems",
                        Credits = 3,
                        Lecturer = "Prof. Robert Johnson",
                        Image = "database.jpg",
                        Category = itCat
                    },
                    new Course
                    {
                        Name = "Corporate Finance",
                        Credits = 3,
                        Lecturer = "Dr. Emily Davis",
                        Image = "finance.jpg",
                        Category = bizCat
                    },
                    new Course
                    {
                        Name = "Principles of Marketing",
                        Credits = 3,
                        Lecturer = "Prof. Michael Wilson",
                        Image = "marketing.jpg",
                        Category = bizCat
                    },
                    new Course
                    {
                        Name = "English Communication Skills",
                        Credits = 2,
                        Lecturer = "Ms. Sarah Brown",
                        Image = "english.jpg",
                        Category = langCat
                    },
                    new Course
                    {
                        Name = "Japanese for Beginners",
                        Credits = 3,
                        Lecturer = "Mrs. Yuki Tanaka",
                        Image = "japanese.jpg",
                        Category = langCat
                    }
                };

                context.Courses.AddRange(courses);
                await context.SaveChangesAsync();
            }
        }
    }
}
