using GymSystem.Data;
using GymSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Collections.Generic;

namespace GymSystem.Controllers
{
    public class PaymentsController : Controller
    {
        ApplicationDbContext context = new ApplicationDbContext();

        [HttpGet]
        public IActionResult GetIndexView(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                var payments = context.Payments.Include(p => p.Customer).ToList();
                ViewBag.TotalAmount = payments.Sum(p => p.Amount);
                return View("Index", payments);
            }
            else
            {
                var payments = context.Payments
                    .Include(p => p.Customer)
                    .Where(p => p.Customer.FullName.Contains(search))
                    .ToList();
                ViewBag.CurrentSearch = search;
                ViewBag.TotalAmount = payments.Sum(p => p.Amount);
                return View("Index", payments);
            }
        }

        [HttpGet]
        public IActionResult Index()
        {
            var payments = context.Payments.Include(p => p.Customer).ToList();
            ViewBag.TotalAmount = payments.Sum(p => p.Amount);
            return View(payments);
        }

        [HttpGet]
        public IActionResult GetDetailsView(int id)
        {
            var payment = context.Payments.Include(p => p.Customer).FirstOrDefault(p => p.Id == id);
            if (payment == null)
                return NotFound();
            return View("Details", payment);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var payment = context.Payments.Include(p => p.Customer).FirstOrDefault(p => p.Id == id);
            if (payment == null)
                return NotFound();
            return View(payment);
        }

        [HttpGet]
        public IActionResult GetCreateView()
        {
            var subscriptions = context.Subscriptions
                .Include(s => s.Customer)
                .Include(s => s.SubscriptionType)
                .ToList();

            var availableCustomers = subscriptions
                .Select(s => new
                {
                    Id = s.Customer.Id,
                    FullName = s.Customer.FullName + " - " + s.SubscriptionType.Name
                })
                .Distinct()
                .ToList();

            ViewBag.CustomersSelectList = new SelectList(availableCustomers, "Id", "FullName");

            ViewBag.PaymentMethodsSelectList = new SelectList(
                Enum.GetValues(typeof(PaymentMethod))
                    .Cast<PaymentMethod>()
                    .Select(pm => new { Value = pm.ToString(), Text = pm.ToString() }),
                "Value", "Text"
            );

            return View("Create");
        }

        [HttpPost]
        public IActionResult AddNew(Payment payment)
        {
            if (ModelState.IsValid)
            {
                context.Payments.Add(payment);
                context.SaveChanges();
                return RedirectToAction("GetIndexView");
            }

            var subscriptions = context.Subscriptions
                .Include(s => s.Customer)
                .Include(s => s.SubscriptionType)
                .ToList();

            var availableCustomers = subscriptions
                .Select(s => new
                {
                    Id = s.Customer.Id,
                    FullName = s.Customer.FullName + " - " + s.SubscriptionType.Name
                })
                .Distinct()
                .ToList();

            ViewBag.CustomersSelectList = new SelectList(availableCustomers, "Id", "FullName");

            ViewBag.PaymentMethodsSelectList = new SelectList(
                Enum.GetValues(typeof(PaymentMethod))
                    .Cast<PaymentMethod>()
                    .Select(pm => new { Value = pm.ToString(), Text = pm.ToString() }),
                "Value", "Text"
            );

            return View("Create", payment);
        }

        [HttpGet]
        public IActionResult GetEditView(int id)
        {
            var payment = context.Payments.Find(id);
            if (payment == null)
                return NotFound();

            var subscriptions = context.Subscriptions
                .Include(s => s.Customer)
                .Include(s => s.SubscriptionType)
                .ToList();

            var availableCustomers = subscriptions
                .Select(s => new
                {
                    Id = s.Customer.Id,
                    FullName = s.Customer.FullName + " - " + s.SubscriptionType.Name
                })
                .Distinct()
                .ToList();

            ViewBag.CustomersSelectList = new SelectList(availableCustomers, "Id", "FullName", payment.CustomerId);

            ViewBag.PaymentMethodsSelectList = new SelectList(
                Enum.GetValues(typeof(PaymentMethod))
                    .Cast<PaymentMethod>()
                    .Select(pm => new { Value = pm.ToString(), Text = pm.ToString() }),
                "Value", "Text", payment.Method.ToString()
            );

            return View("Edit", payment);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var payment = context.Payments.Find(id);
            if (payment == null)
                return NotFound();
            return View(payment);
        }

        [HttpPost]
        public IActionResult EditCurrent(Payment payment)
        {
            if (ModelState.IsValid)
            {
                context.Payments.Update(payment);
                context.SaveChanges();
                return RedirectToAction("GetIndexView");
            }

            var subscriptions = context.Subscriptions
                .Include(s => s.Customer)
                .Include(s => s.SubscriptionType)
                .ToList();

            var availableCustomers = subscriptions
                .Select(s => new
                {
                    Id = s.Customer.Id,
                    FullName = s.Customer.FullName + " - " + s.SubscriptionType.Name
                })
                .Distinct()
                .ToList();

            ViewBag.CustomersSelectList = new SelectList(availableCustomers, "Id", "FullName", payment.CustomerId);

            ViewBag.PaymentMethodsSelectList = new SelectList(
                Enum.GetValues(typeof(PaymentMethod))
                    .Cast<PaymentMethod>()
                    .Select(pm => new { Value = pm.ToString(), Text = pm.ToString() }),
                "Value", "Text", payment.Method.ToString()
            );

            return View("Edit", payment);
        }

        [HttpGet]
        public IActionResult GetDeleteView(int id)
        {
            var payment = context.Payments.Include(p => p.Customer).FirstOrDefault(p => p.Id == id);
            if (payment == null)
                return NotFound();

            return View("Delete", payment);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var payment = context.Payments.Include(p => p.Customer).FirstOrDefault(p => p.Id == id);
            if (payment == null)
                return NotFound();
            return View(payment);
        }

        [HttpPost]
        public IActionResult DeleteCurrent(int id)
        {
            var payment = context.Payments.Find(id);
            if (payment == null)
                return NotFound();

            context.Payments.Remove(payment);
            context.SaveChanges();
            return RedirectToAction("GetIndexView");
        }
    }
}
