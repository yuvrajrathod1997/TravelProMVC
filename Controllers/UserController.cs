using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelProMVC.Models;
using TravelProMVC.Services;
using TravelProMVC.ViewModels;

namespace TravelProMVC.Controllers
{
    [Authorize(Roles = "User")]
    public class UserController : Controller
    {
        public IActionResult Booking()
        {
            var username = User.FindFirstValue(ClaimTypes.Name) ?? "";
            return View(new UserBookingVM
            {
                NewBooking = new Booking { TravelDate = DateTime.Today.AddDays(1) },
                MyBookings = DataService.Bookings.Where(b => b.CreatedByUser == username).OrderByDescending(b => b.CreatedAt).ToList(),
                Locations  = DataService.Locations.Where(l => l.IsActive).ToList(),
                Vehicles   = DataService.Vehicles.Where(v => v.Status == VehicleStatus.Available).ToList(),
                Drivers    = DataService.Drivers.Where(d => d.Status == DriverStatus.Active).ToList(),
                Customers  = DataService.Customers.Where(c => c.IsActive).ToList()
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CreateBooking(Booking newBooking)
        {
            ModelState.Remove("BookingCode");
            ModelState.Remove("CreatedByUser");
            ModelState.Remove("SpecialReq");
            if (!ModelState.IsValid) { TempData["Error"] = "Please fill all required fields."; return RedirectToAction(nameof(Booking)); }
            newBooking.CreatedByUser = User.FindFirstValue(ClaimTypes.Name);
            DataService.AddBooking(newBooking);
            TempData["Success"] = $"Booking {newBooking.BookingCode} confirmed!";
            return RedirectToAction(nameof(Booking));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CancelBooking(int id)
        {
            var username = User.FindFirstValue(ClaimTypes.Name);
            var booking  = DataService.GetBooking(id);
            if (booking != null && booking.CreatedByUser == username)
            { booking.Status = BookingStatus.Cancelled; DataService.UpdateBooking(booking); TempData["Success"] = "Booking cancelled."; }
            return RedirectToAction(nameof(Booking));
        }

        public IActionResult SearchVehicle(string? filterType, int? minCapacity, string? filterAC, string? sortBy)
        {
            var list = DataService.Vehicles.Where(v => v.Status == VehicleStatus.Available).AsEnumerable();
            if (!string.IsNullOrWhiteSpace(filterType)) list = list.Where(v => v.VehicleType == filterType);
            if (minCapacity.HasValue) list = list.Where(v => v.Capacity >= minCapacity.Value);
            if (filterAC == "yes") list = list.Where(v => v.HasAC);
            if (filterAC == "no")  list = list.Where(v => !v.HasAC);
            list = sortBy switch { "price_desc" => list.OrderByDescending(v => v.RatePerKm), "capacity" => list.OrderByDescending(v => v.Capacity), _ => list.OrderBy(v => v.RatePerKm) };
            return View(new SearchVehicleVM { Results = list.ToList(), Drivers = DataService.Drivers.ToList(), FilterType = filterType, MinCapacity = minCapacity, FilterAC = filterAC, SortBy = sortBy });
        }
    }
}
