using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using System.Linq;
using System.Collections.Generic;

namespace LibraryManagementSystem.Controllers
{
    public class FineController : Controller
    {
        private readonly ApplicationDbContext db;

        public FineController(ApplicationDbContext context)
        {
            db = context;
        }

        public IActionResult Index()
        {
            List<Fine> fines = db.Fines.ToList();

            return View(fines);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Fine fine)
        {
            fine.Reason = "Library Fine";

            db.Fines.Add(fine);

            db.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            Fine fine = db.Fines.Find(id);

            return View(fine);
        }

        [HttpPost]
        public IActionResult Edit(Fine fine)
        {
            Fine existingFine = db.Fines.Find(fine.FineId);

            if (existingFine != null)
            {
                existingFine.Amount = fine.Amount;

                existingFine.IsPaid = fine.IsPaid;

                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, bool isPaid)
        {
            Fine fine = db.Fines.Find(id);

            if (fine != null)
            {
                fine.IsPaid = isPaid;

                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            Fine fine = db.Fines.Find(id);

            if (fine != null)
            {
                db.Fines.Remove(fine);

                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}