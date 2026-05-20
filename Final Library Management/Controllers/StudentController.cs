using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using System.Linq;
using System;

namespace LibraryManagementSystem.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext db;

        public StudentController(ApplicationDbContext context)
        {
            db = context;
        }

        public IActionResult Dashboard()
        {
            List<Book> books = db.Books.ToList();

            return View(books);
        }

        public IActionResult BookNow(int id)
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");

            if (studentId == null)
            {
                return RedirectToAction("StudentLogin", "Account");
            }

            Book book = db.Books.Find(id);

            if (book == null)
            {
                return NotFound();
            }

            if (book.Quantity <= 0)
            {
                TempData["Message"] = "Book not available.";

                return RedirectToAction("Dashboard");
            }

            Reservation reservation = new Reservation();

            reservation.StudentId = studentId.Value;
            reservation.BookId = book.BookId;
            reservation.ReservationDate = DateTime.Now;
            reservation.Status = "Booked";

            db.Reservations.Add(reservation);

            book.Quantity = book.Quantity - 1;

            db.SaveChanges();

            TempData["Message"] = "Book booked successfully!";

            return RedirectToAction("Dashboard");
        }

        public IActionResult MyBookings()
        {
            int? studentId = HttpContext.Session.GetInt32("StudentId");

            List<Reservation> bookings = db.Reservations
                .Where(x => x.StudentId == studentId.Value)
                .ToList();

            return View(bookings);
        }

        public IActionResult DeleteBooking(int id)
        {
            Reservation booking = db.Reservations.Find(id);

            if (booking != null)
            {
                Book book = db.Books.Find(booking.BookId);

                if (book != null)
                {
                    book.Quantity = book.Quantity + 1;
                }

                db.Reservations.Remove(booking);

                db.SaveChanges();
            }

            return RedirectToAction("MyBookings");
        }
    }
}