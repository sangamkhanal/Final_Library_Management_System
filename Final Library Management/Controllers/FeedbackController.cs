using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class FeedbackController : Controller
    {
        private static List<Feedback> feedbacks = new List<Feedback>();

        public IActionResult Index()
        {
            return View(feedbacks);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Feedback feedback)
        {
            feedback.FeedbackId = feedbacks.Count + 1;

            feedbacks.Add(feedback);

            return RedirectToAction("Index");
        }
    }
}