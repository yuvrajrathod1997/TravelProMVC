using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TravelProMVC.Models;
using TravelProMVC.Services;
using TravelProMVC.ViewModels;

namespace TravelProMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BookingController : Controller
    {
        public IActionResult Index(string? search, string? filterStatus)
        {
            var list = DataService.Bookings.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
                list = list.Where(b => b.BookingCode.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                       DataService.CustomerName(b.CustomerId).Contains(search, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(filterStatus) && Enum.TryParse<BookingStatus>(filterStatus, out var st))
                list = list.Where(b => b.Status == st);
            return View(new BookingIndexVM { Bookings = list.OrderByDescending(b => b.CreatedAt).ToList(), SearchTerm = search, FilterStatus = filterStatus });
        }

        public IActionResult Create() => View(BuildFormVM(new Booking()));

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(Booking newBooking)
        {
            ClearNavProps();
            if (!ModelState.IsValid) return View(BuildFormVM(newBooking));
            newBooking.CreatedByUser = User.FindFirstValue(ClaimTypes.Name);
            DataService.AddBooking(newBooking);
            TempData["Success"] = $"Booking {newBooking.BookingCode} created.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var b = DataService.GetBooking(id);
            if (b == null) return NotFound();
            return View(BuildFormVM(b));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(Booking updatedBooking)
        {
            ClearNavProps();
            if (!ModelState.IsValid) return View(BuildFormVM(updatedBooking));
            DataService.UpdateBooking(updatedBooking);
            TempData["Success"] = "Booking updated.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var b = DataService.GetBooking(id);
            if (b == null) return NotFound();
            ViewBag.CustomerName = DataService.CustomerName(b.CustomerId);
            ViewBag.VehicleInfo  = DataService.VehicleInfo(b.VehicleId);
            ViewBag.VehicleType  = DataService.VehicleType(b.VehicleId);
            ViewBag.DriverName   = DataService.DriverName(b.DriverId);
            ViewBag.FromLoc      = DataService.LocationName(b.FromLocId);
            ViewBag.ToLoc        = DataService.LocationName(b.ToLocId);
            return View(b);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            DataService.DeleteBooking(id);
            TempData["Success"] = "Booking deleted.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            var b = DataService.GetBooking(id);
            if (b != null && Enum.TryParse<BookingStatus>(status, out var st))
            { b.Status = st; DataService.UpdateBooking(b); TempData["Success"] = $"Status updated to {st}."; }
            return RedirectToAction(nameof(Details), new { id });
        }

        private static BookingFormVM BuildFormVM(Booking b) => new()
        {
            Booking   = b,
            Customers = DataService.Customers.Where(c => c.IsActive).ToList(),
            Vehicles  = DataService.Vehicles.ToList(),
            Drivers   = DataService.Drivers.Where(d => d.Status != DriverStatus.Inactive).ToList(),
            Locations = DataService.Locations.Where(l => l.IsActive).ToList()
        };

        private void ClearNavProps()
        {
            ModelState.Remove("BookingCode");
            ModelState.Remove("CreatedByUser");
            ModelState.Remove("SpecialReq");
        }
    }

    [Authorize(Roles = "Admin")]
    public class ReportController : Controller
    {
        public IActionResult DriverSummary()
        {
            var monthStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var rows = DataService.Drivers.Select(d => new DriverRowVM
            {
                Driver          = d,
                AssignedVehicle = DataService.DriverVehicle(d.Id),
                TotalTrips      = DataService.Bookings.Count(b => b.DriverId == d.Id),
                TripsThisMonth  = DataService.Bookings.Count(b => b.DriverId == d.Id && b.CreatedAt >= monthStart),
                Revenue         = DataService.Bookings.Where(b => b.DriverId == d.Id && b.Status != BookingStatus.Cancelled).Sum(b => b.Amount)
            }).ToList();

            return View(new DriverSummaryVM
            {
                Rows        = rows,
                TotalActive = DataService.Drivers.Count(d => d.Status == DriverStatus.Active),
                OnTrip      = DataService.Drivers.Count(d => d.Status == DriverStatus.OnTrip),
                AvgRating   = DataService.Drivers.Any() ? DataService.Drivers.Average(d => d.Rating) : 0,
                TotalTrips  = DataService.Bookings.Count
            });
        }

        public IActionResult BookingSummary()
        {
            var bookings = DataService.Bookings;
            var today    = DateTime.Today;

            var monthly = Enumerable.Range(0, 6).Select(i =>
            {
                var d = new DateTime(today.Year, today.Month, 1).AddMonths(-5 + i);
                return new MonthlyStatVM
                {
                    Month   = d.ToString("MMM yy"),
                    Count   = bookings.Count(b => b.TravelDate.Year == d.Year && b.TravelDate.Month == d.Month),
                    Revenue = bookings.Where(b => b.TravelDate.Year == d.Year && b.TravelDate.Month == d.Month && b.Status != BookingStatus.Cancelled).Sum(b => b.Amount)
                };
            }).ToList();

            var routes = bookings.GroupBy(b => $"{DataService.LocationName(b.FromLocId)} → {DataService.LocationName(b.ToLocId)}")
                .Select(g => new RouteStatVM { Route = g.Key, Count = g.Count(), Revenue = g.Sum(b => b.Amount), AvgFare = g.Average(b => b.Amount) })
                .OrderByDescending(r => r.Count).Take(10).ToList();

            var vTypes = bookings.GroupBy(b => DataService.VehicleType(b.VehicleId))
                .Select(g => new VehTypeStatVM { Type = g.Key, Count = g.Count(), Revenue = g.Sum(b => b.Amount) }).ToList();

            return View(new BookingSummaryVM
            {
                Total     = bookings.Count,
                Completed = bookings.Count(b => b.Status == BookingStatus.Completed),
                Cancelled = bookings.Count(b => b.Status == BookingStatus.Cancelled),
                Revenue   = bookings.Where(b => b.Status != BookingStatus.Cancelled).Sum(b => b.Amount),
                Monthly   = monthly, Routes = routes, VehTypes = vTypes
            });
        }
    }
}
