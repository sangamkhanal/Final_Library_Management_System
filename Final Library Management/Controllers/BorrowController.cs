using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class BorrowController : Controller
    {
        private static List<Borrow> borrows = new List<Borrow>();

        public IActionResult Index()
        {
            return View(borrows);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Borrow borrow)
        {
            borrow.BorrowId = borrows.Count + 1;

            borrows.Add(borrow);

            return RedirectToAction("Index");
        }
    }
}