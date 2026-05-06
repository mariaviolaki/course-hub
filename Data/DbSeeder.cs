using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CourseHub.Models.Courses;

namespace CourseHub.Data
{
    public static class DbSeeder
    {
        public static void Seed(CourseHubContext context)
        {
            return;
            if (!context.Courses.Any())
            {
                Course[] courses =
                {
                    // Computer Science
                    new Course()
                    {
                        Name = "Introduction to Programming",
                        Category = CourseCategory.ComputerScience,
                        Level = CourseLevel.Beginner,
                        Price = 50m,
                        CreatedAt = new DateTime(2023, 4, 23),
                        Description = "Learn the fundamentals of programming using basic syntax, logic, and problem-solving techniques.",
                        ImageName = "1777294790.jpg"
                    },

                    new Course()
                    {
                        Name = "Algorithms and Data Structures",
                        Category = CourseCategory.ComputerScience,
                        Level = CourseLevel.Intermediate,
                        Price = 67.99m,
                        CreatedAt = new DateTime(2020, 2, 5),
                        Description = "Understand core data structures and algorithms for efficient problem solving and coding interviews.",
                        ImageName = "1777294832.png"
                    },

                    new Course()
                    {
                        Name = "Web Development Basics",
                        Category = CourseCategory.ComputerScience,
                        Level = CourseLevel.Beginner,
                        Price = 120m,
                        CreatedAt = new DateTime(2022, 9, 1),
                        Description = "Build simple websites using HTML, CSS, and JavaScript fundamentals.",
                        ImageName = "1777294965.jpg"
                    },

                    new Course()
                    {
                        Name = "Advanced Algorithms",
                        Category = CourseCategory.ComputerScience,
                        Level = CourseLevel.Expert,
                        Price = 199.99m,
                        CreatedAt = new DateTime(2021, 6, 15),
                        Description = "Deep dive into complex algorithms, optimization techniques, and advanced problem-solving strategies.",
                        ImageName = "1777294986.jpg"
                    },

                    new Course()
                    {
                        Name = "Database Design",
                        Category = CourseCategory.ComputerScience,
                        Level = CourseLevel.Intermediate,
                        Price = 95m,
                        CreatedAt = new DateTime(2020, 3, 10),
                        Description = "Learn relational database design, normalization, and SQL fundamentals for scalable systems."
                    },

                    // English
                    new Course()
                    {
                        Name = "English Grammar Basics",
                        Category = CourseCategory.English,
                        Level = CourseLevel.Beginner,
                        Price = 40m,
                        CreatedAt = new DateTime(2019, 1, 20),
                        Description = "Master basic English grammar rules, sentence structure, and everyday usage.",
                        ImageName = "1777295148.jpg"
                    },

                    new Course()
                    {
                        Name = "English Literature",
                        Category = CourseCategory.English,
                        Level = CourseLevel.Expert,
                        Price = 80m,
                        CreatedAt = new DateTime(2018, 11, 10),
                        Description = "Explore major works of English literature and analyze themes, style, and historical context."
                    },

                    new Course()
                    {
                        Name = "Shakespeare Studies",
                        Category = CourseCategory.English,
                        Level = CourseLevel.Intermediate,
                        Price = 110m,
                        CreatedAt = new DateTime(2017, 5, 12),
                        Description = "Study Shakespeare’s plays, language, and influence on English literature."
                    },

                    new Course()
                    {
                        Name = "Creative Writing Masterclass",
                        Category = CourseCategory.English,
                        Level = CourseLevel.Expert,
                        Price = 150m,
                        CreatedAt = new DateTime(2023, 8, 30),
                        Description = "Develop advanced storytelling, character building, and narrative techniques for creative writing."
                    },

                    // edge case (over max price — should be filtered out)
                    new Course()
                    {
                        Name = "Private Tutoring (Premium)",
                        Category = CourseCategory.English,
                        Level = CourseLevel.Expert,
                        Price = 250m,
                        CreatedAt = new DateTime(2024, 1, 1),
                        Description = "One-on-one premium tutoring sessions tailored to advanced English learning needs."
                    }
                };

                context.Courses.AddRange(courses);
                context.SaveChanges();
            }
        }
    }
}
