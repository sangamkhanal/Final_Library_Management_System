using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using System.Collections.Generic;

namespace LibraryManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Book> books = new List<Book>()
            {
                new Book
                {
                    BookId = 1,
                    Title = "Atomic Habits",
                    Author = "James Clear",
                    Genre = "Motivation",
                    ISBN = "9780735211292",
                    Quantity = 10,
                    Description = "Build good habits and break bad habits.",
                    BookImage = "https://covers.openlibrary.org/b/isbn/9780735211292-L.jpg"
                },

                new Book
                {
                    BookId = 2,
                    Title = "Think and Grow Rich",
                    Author = "Napoleon Hill",
                    Genre = "Success",
                    ISBN = "9781585424337",
                    Quantity = 7,
                    Description = "A classic personal development book.",
                    BookImage = "https://covers.openlibrary.org/b/isbn/9781585424337-L.jpg"
                },

                new Book
                {
                    BookId = 3,
                    Title = "Rich Dad Poor Dad",
                    Author = "Robert Kiyosaki",
                    Genre = "Finance Motivation",
                    ISBN = "9781612680194",
                    Quantity = 5,
                    Description = "Learn financial freedom and investing.",
                    BookImage = "https://covers.openlibrary.org/b/isbn/9781612680194-L.jpg"
                },

                new Book
                {
                    BookId = 4,
                    Title = "The Power of Positive Thinking",
                    Author = "Norman Vincent Peale",
                    Genre = "Self Improvement",
                    ISBN = "9780743234801",
                    Quantity = 8,
                    Description = "Positive mindset and motivation.",
                    BookImage = "https://covers.openlibrary.org/b/isbn/9780743234801-L.jpg"
                },

                new Book
                {
                    BookId = 5,
                    Title = "The 7 Habits of Highly Effective People",
                    Author = "Stephen Covey",
                    Genre = "Leadership",
                    ISBN = "9781982137274",
                    Quantity = 6,
                    Description = "Improve leadership and productivity.",
                    BookImage = "https://covers.openlibrary.org/b/isbn/9781982137274-L.jpg"
                },

                new Book
                {
                    BookId = 6,
                    Title = "Can't Hurt Me",
                    Author = "David Goggins",
                    Genre = "Mental Toughness",
                    ISBN = "9781544512280",
                    Quantity = 9,
                    Description = "Master your mind and defy the odds.",
                    BookImage = "https://covers.openlibrary.org/b/isbn/9781544512280-L.jpg"
                }
            };

            return View(books);
        }
    }
}