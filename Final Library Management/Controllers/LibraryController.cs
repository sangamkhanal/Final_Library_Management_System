using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class LibraryController : Controller
    {
        private static List<Library> libraries = new List<Library>();

        public IActionResult Index()
        {
            return View(libraries);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Library library)
        {
            library.LibraryId = libraries.Count + 1;

            libraries.Add(library);

            return RedirectToAction("Index");
        }
    }
}