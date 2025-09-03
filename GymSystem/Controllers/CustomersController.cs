using GymSystem.Data;
using GymSystem.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext context = new ApplicationDbContext();
        private readonly IWebHostEnvironment webHostEnvironment;

        public CustomersController(IWebHostEnvironment webHostEnvironment)
        {
            this.webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public IActionResult Index(string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return View(context.Customers.ToList());
            }

            var customers = context.Customers
                .Where(c => c.FullName.Contains(search) || c.Email.Contains(search))
                .ToList();

            ViewBag.CurrentSearch = search;
            return View(customers);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var customer = context.Customers.FirstOrDefault(c => c.Id == id);
            if (customer is null)
                return NotFound();

            return View(customer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            if (customer.DateOfBirth.AddYears(18) > DateTime.Now)
                ModelState.AddModelError("DateOfBirth", "Customer must be at least 18 years old.");

            if (ModelState.IsValid)
            {
                if (customer.ImageFile == null)
                {
                    customer.ImagePath = "\\images\\No_Image_Available.png";
                }
                else
                {
                    Guid imgGuid = Guid.NewGuid();
                    string imgExtension = Path.GetExtension(customer.ImageFile.FileName);
                    string imgName = imgGuid + imgExtension;
                    customer.ImagePath = "\\images\\customers\\" + imgName;

                    string imgFullPath = Path.Combine(webHostEnvironment.WebRootPath, "images", "customers", imgName);
                    using (var fileStream = new FileStream(imgFullPath, FileMode.Create))
                    {
                        customer.ImageFile.CopyTo(fileStream);
                    }
                }

                context.Customers.Add(customer);
                context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(customer);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var customer = context.Customers.FirstOrDefault(c => c.Id == id);
            if (customer is null)
                return NotFound();

            return View(customer);
        }

        [HttpPost]
        public IActionResult Edit(Customer customer)
        {
            if (customer.DateOfBirth.AddYears(18) > DateTime.Now)
                ModelState.AddModelError("DateOfBirth", "Customer must be at least 18 years old.");

            if (ModelState.IsValid)
            {
                var oldCustomer = context.Customers.AsNoTracking().FirstOrDefault(c => c.Id == customer.Id);
                if (oldCustomer == null)
                    return NotFound();

                if (customer.ImageFile != null)
                {
                    if (!string.IsNullOrEmpty(oldCustomer.ImagePath) && !oldCustomer.ImagePath.Contains("No_Image_Available.png"))
                    {
                        string oldImageFullPath = Path.Combine(webHostEnvironment.WebRootPath, oldCustomer.ImagePath.TrimStart('\\'));
                        if (System.IO.File.Exists(oldImageFullPath))
                            System.IO.File.Delete(oldImageFullPath);
                    }

                    Guid imgGuid = Guid.NewGuid();
                    string imgExtension = Path.GetExtension(customer.ImageFile.FileName);
                    string imgName = imgGuid + imgExtension;
                    customer.ImagePath = "\\images\\customers\\" + imgName;

                    string imgFullPath = Path.Combine(webHostEnvironment.WebRootPath, "images", "customers", imgName);
                    using (var fileStream = new FileStream(imgFullPath, FileMode.Create))
                    {
                        customer.ImageFile.CopyTo(fileStream);
                    }
                }
                else
                {
                    customer.ImagePath = oldCustomer.ImagePath;
                }

                context.Customers.Update(customer);
                context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(customer);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var customer = context.Customers.FirstOrDefault(c => c.Id == id);
            if (customer is null)
                return NotFound();

            return View(customer);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var customer = context.Customers.Find(id);
            if (customer == null)
                return NotFound();

            if (!string.IsNullOrEmpty(customer.ImagePath) && !customer.ImagePath.Contains("No_Image_Available.png"))
            {
                string imgFullPath = Path.Combine(webHostEnvironment.WebRootPath, customer.ImagePath.TrimStart('\\'));
                if (System.IO.File.Exists(imgFullPath))
                    System.IO.File.Delete(imgFullPath);
            }

            context.Customers.Remove(customer);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
