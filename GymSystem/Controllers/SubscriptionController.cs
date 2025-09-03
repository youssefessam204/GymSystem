using GymSystem.Data;
using GymSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace GymSystem.Controllers
{
    public class SubscriptionsController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        [HttpGet]
        public IActionResult Index(string? search)
        {
            var subscriptions = context.Subscriptions
                .Include(s => s.Customer)
                .Include(s => s.SubscriptionType)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                subscriptions = subscriptions.Where(s =>
                    s.Customer.FullName.Contains(search) ||
                    s.SubscriptionType.Name.Contains(search));
                ViewBag.CurrentSearch = search;
            }

            return View(subscriptions.ToList());
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var subscription = context.Subscriptions
                .Include(s => s.Customer)
                .Include(s => s.SubscriptionType)
                .FirstOrDefault(s => s.Id == id);

            if (subscription == null)
                return NotFound();

            return View(subscription);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var subscribedCustomerIds = context.Subscriptions
                .Where(s => s.EndDate >= DateTime.Today)
                .Select(s => s.CustomerId)
                .ToList();

            var availableCustomers = context.Customers
                .Where(c => !subscribedCustomerIds.Contains(c.Id))
                .ToList();

            ViewBag.Customers = availableCustomers;
            ViewBag.SubscriptionTypes = context.SubscriptionTypes.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Subscription subscription)
        {
            if (ModelState.IsValid)
            {
                var subscriptionType = context.SubscriptionTypes.Find(subscription.SubscriptionTypeId);
                if (subscriptionType != null)
                {
                    subscription.EndDate = subscription.StartDate.AddDays(subscriptionType.DurationInDays);
                }

                context.Subscriptions.Add(subscription);
                context.SaveChanges();
                return RedirectToAction("Index");
            }

            var subscribedCustomerIds = context.Subscriptions
                .Where(s => s.EndDate >= DateTime.Today)
                .Select(s => s.CustomerId)
                .ToList();

            ViewBag.Customers = context.Customers
                .Where(c => !subscribedCustomerIds.Contains(c.Id))
                .ToList();

            ViewBag.SubscriptionTypes = context.SubscriptionTypes.ToList();

            return View(subscription);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var subscription = context.Subscriptions.Find(id);
            if (subscription == null)
                return NotFound();

            ViewBag.Customers = context.Customers.ToList();
            ViewBag.SubscriptionTypes = context.SubscriptionTypes.ToList();

            return View(subscription);
        }

        [HttpPost]
        public IActionResult Edit(Subscription subscription)
        {
            if (ModelState.IsValid)
            {
                var subscriptionType = context.SubscriptionTypes.Find(subscription.SubscriptionTypeId);
                if (subscriptionType != null)
                {
                    subscription.EndDate = subscription.StartDate.AddDays(subscriptionType.DurationInDays);
                }

                context.Subscriptions.Update(subscription);
                context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Customers = context.Customers.ToList();
            ViewBag.SubscriptionTypes = context.SubscriptionTypes.ToList();

            return View(subscription);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var subscription = context.Subscriptions
                .Include(s => s.Customer)
                .Include(s => s.SubscriptionType)
                .FirstOrDefault(s => s.Id == id);

            if (subscription == null)
                return NotFound();

            return View(subscription);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        public IActionResult DeleteConfirmed(int id)
        {
            var subscription = context.Subscriptions.Find(id);
            if (subscription == null)
                return NotFound();

            context.Subscriptions.Remove(subscription);
            context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
