using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EFCoreMigration.Data;
using EFCoreMigration.Models;

namespace EFCoreMigration.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        // ✅ AppDbContext injected automatically — no 'new' needed
        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        // ─────────────────────────────────────────
        // GET: /Student/Seed  → Adds sample data
        // ─────────────────────────────────────────
        public IActionResult Student()
        {
            if (_context.Students.Any())
            {
                return RedirectToAction("Index"); 
            }
            // Add Students
            var student1 = new Student { SName = "Devika", SEmail = "devika123@gmail.com" };
            var student2 = new Student { SName = "Sujith", SEmail = "sujith67@gmail.com" };
            _context.Students.AddRange(student1, student2);
            _context.SaveChanges();

            // Add Courses
            var course1 = new Course { Title = "Data Mining 101", Credits = 3 };
            var course2 = new Course { Title = "Microwave Radiations 201", Credits = 4 };
            _context.Courses.AddRange(course1, course2);
            _context.SaveChanges();

            // Add Enrollments
            _context.Enrollments.AddRange(
                new Enrollment { StudentId = student1.StudentId, CourseId = course1.CourseId, Grade = "A" },
                new Enrollment { StudentId = student1.StudentId, CourseId = course2.CourseId, Grade = "B+" },
                new Enrollment { StudentId = student2.StudentId, CourseId = course1.CourseId, Grade = "A-" }
            );
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // ─────────────────────────────────────────
        // GET: /Student  → Shows all enrollments
        // ─────────────────────────────────────────
        public IActionResult Index()
        {
            var enrollments = _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Select(e => new EnrollmentViewModel
                {
                    StudentName = e.Student.SName,
                    CourseName = e.Course.Title,
                    Grade = e.Grade
                }).ToList();

            return View(enrollments);
        }
    }

    // ViewModel for display
    public class EnrollmentViewModel
    {
        public string StudentName { get; set; } = "";
        public string CourseName { get; set; } = "";
        public string? Grade { get; set; }
    }
}