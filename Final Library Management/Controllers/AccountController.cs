using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using System.Linq;

namespace LibraryManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext db;

        public AccountController(ApplicationDbContext context)
        {
            db = context;
        }

        public IActionResult StudentLogin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult StudentLogin(Student student)
        {
            Student validStudent = db.Students.FirstOrDefault(x =>
                x.Email == student.Email &&
                x.Password == student.Password);

            if (validStudent != null)
            {
                HttpContext.Session.SetInt32("StudentId", validStudent.StudentId);

                return RedirectToAction("Dashboard", "Student");
            }

            ViewBag.Message = "Invalid Student Login";

            return View();
        }

        public IActionResult AdminLogin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AdminLogin(Admin admin)
        {
            Admin validAdmin = db.Admins.FirstOrDefault(x =>
                x.Username == admin.Username &&
                x.Password == admin.Password);

            if (validAdmin != null)
            {
                HttpContext.Session.SetInt32("AdminId", validAdmin.AdminId);

                return RedirectToAction("Dashboard", "Admin");
            }

            ViewBag.Message = "Invalid Admin Login";

            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Student student)
        {
            db.Students.Add(student);

            db.SaveChanges();

            return RedirectToAction("StudentLogin");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("StudentLogin");
        }
    }
}