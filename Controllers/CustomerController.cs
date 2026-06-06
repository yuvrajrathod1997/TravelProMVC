using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelProMVC.Models;
using TravelProMVC.Services;
using TravelProMVC.ViewModels;

namespace TravelProMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CustomerController : Controller
    {
        public IActionResult Index(string? search)
        {
            var list = DataService.Customers.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
                list = list.Where(c => c.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                       c.Email.Contains(search,    StringComparison.OrdinalIgnoreCase) ||
                                       c.Phone.Contains(search,    StringComparison.OrdinalIgnoreCase) ||
                                       c.City.Contains(search,     StringComparison.OrdinalIgnoreCase));
            return View(new CustomerIndexVM { Customers = list.ToList(), SearchTerm = search });
        }

        public IActionResult Create() => View(new Customer());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(Customer model)
        {
            if (!ModelState.IsValid) return View(model);
            DataService.AddCustomer(model);
            TempData["Success"] = "Customer added successfully.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var c = DataService.GetCustomer(id);
            if (c == null) return NotFound();
            return View(c);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(Customer model)
        {
            if (!ModelState.IsValid) return View(model);
            DataService.UpdateCustomer(model);
            TempData["Success"] = "Customer updated.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var c = DataService.GetCustomer(id);
            if (c == null) return NotFound();
            ViewBag.Bookings = DataService.Bookings.Where(b => b.CustomerId == id).ToList();
            return View(c);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            DataService.DeleteCustomer(id);
            TempData["Success"] = "Customer deactivated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
