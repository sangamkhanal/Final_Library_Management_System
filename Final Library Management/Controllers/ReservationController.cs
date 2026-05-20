using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Controllers
{
    public class ReservationController : Controller
    {
        private static List<Reservation> reservations = new List<Reservation>();

        public IActionResult Index()
        {
            return View(reservations);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Reservation reservation)
        {
            reservation.ReservationId = reservations.Count + 1;

            reservations.Add(reservation);

            return RedirectToAction("Index");
        }
    }
}