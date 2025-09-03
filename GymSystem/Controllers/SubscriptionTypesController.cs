using GymSystem.Data;
using GymSystem.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace GymSystem.Controllers
{
    public class SubscriptionTypesController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        [HttpGet]
        public IActionResult Index(string search = "")
        {
            var subscriptionTypes = context.SubscriptionTypes
                .Where(s => string.IsNullOrEmpty(search) || s.Name.Contains(search))
                .ToList();
            ViewBag.CurrentSearch = search;
            return View(subscriptionTypes);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var subscriptionType = context.SubscriptionTypes.FirstOrDefault(s => s.Id == id);
            if (subscriptionType == null)
                return NotFound();

            return View(subscriptionType);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(SubscriptionType subscriptionType)
        {
            if (ModelState.IsValid)
            {
                context.SubscriptionTypes.Add(subscriptionType);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(subscriptionType);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var subscriptionType = context.SubscriptionTypes.FirstOrDefault(s => s.Id == id);
            if (subscriptionType == null)
                return NotFound();

            return View(subscriptionType);
        }

        [HttpPost]
        public IActionResult Edit(SubscriptionType subscriptionType)
        {
            if (ModelState.IsValid)
            {
                context.SubscriptionTypes.Update(subscriptionType);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(subscriptionType);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var subscriptionType = context.SubscriptionTypes.FirstOrDefault(s => s.Id == id);
            if (subscriptionType == null)
                return NotFound();

            return View(subscriptionType);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var subscriptionType = context.SubscriptionTypes.Find(id);
            if (subscriptionType == null)
                return NotFound();

            context.SubscriptionTypes.Remove(subscriptionType);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
