using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem.Controllers
{
    public class UserController : Controller
    {
        private static List<User> users = new List<User>();

        public IActionResult Index()
        {
            return View(users);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(User user)
        {
            user.UserId = users.Count + 1;
            users.Add(user);

            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var user = users.FirstOrDefault(x => x.UserId == id);

            return View(user);
        }

        public IActionResult Edit(int id)
        {
            var user = users.FirstOrDefault(x => x.UserId == id);

            return View(user);
        }

        [HttpPost]
        public IActionResult Edit(User updatedUser)
        {
            var user = users.FirstOrDefault(x => x.UserId == updatedUser.UserId);

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var user = users.FirstOrDefault(x => x.UserId == id);

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var user = users.FirstOrDefault(x => x.UserId == id);

            users.Remove(user);

            return RedirectToAction("Index");
        }
    }
}