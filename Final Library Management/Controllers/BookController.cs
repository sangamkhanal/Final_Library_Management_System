using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using System.Linq;
using System.Collections.Generic;

namespace LibraryManagementSystem.Controllers
{
    public class BookController : Controller
    {
        private readonly ApplicationDbContext db;

        public BookController(ApplicationDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            List<Book> books = db.Books.ToList();
            return View(books);
        }

        public IActionResult Create()
        {
            int? adminId = HttpContext.Session.GetInt32("AdminId");

            if (adminId == null)
            {
                return RedirectToAction("AdminLogin", "Account");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Create(Book book)
        {
            int? adminId = HttpContext.Session.GetInt32("AdminId");

            if (adminId == null)
            {
                return RedirectToAction("AdminLogin", "Account");
            }

            db.Books.Add(book);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Book book = db.Books.Find(id);
            return View(book);
        }

        [HttpPost]
        public IActionResult Edit(Book book)
        {
            db.Books.Update(book);
            db.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            Book book = db.Books.Find(id);
            return View(book);
        }

        [HttpPost]
        public IActionResult Delete(Book book)
        {
            db.Books.Remove(book);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}