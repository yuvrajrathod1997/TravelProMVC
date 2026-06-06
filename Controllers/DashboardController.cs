using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelProMVC.Models;
using TravelProMVC.Services;
using TravelProMVC.ViewModels;

namespace TravelProMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            var today    = DateTime.Today;
            var bookings = DataService.Bookings;

            var monthly = new List<MonthlyStatVM>();
            for (int i = 5; i >= 0; i--)
            {
                var d = new DateTime(today.Year, today.Month, 1).AddMonths(-i);
                monthly.Add(new MonthlyStatVM
                {
                    Month   = d.ToString("MMM"),
                    Count   = bookings.Count(b => b.TravelDate.Year == d.Year && b.TravelDate.Month == d.Month),
                    Revenue = bookings.Where(b => b.TravelDate.Year == d.Year && b.TravelDate.Month == d.Month && b.Status != BookingStatus.Cancelled).Sum(b => b.Amount)
                });
            }

            return View(new DashboardVM
            {
                TotalBookings  = bookings.Count,
                ActiveVehicles = DataService.Vehicles.Count(v => v.Status == VehicleStatus.Available),
                TotalRevenue   = bookings.Where(b => b.Status != BookingStatus.Cancelled).Sum(b => b.Amount),
                TotalCustomers = DataService.Customers.Count(c => c.IsActive),
                BookingsToday  = bookings.Count(b => b.CreatedAt.Date == today),
                ActiveDrivers  = DataService.Drivers.Count(d => d.Status == DriverStatus.Active),
                RecentBookings = bookings.OrderByDescending(b => b.CreatedAt).Take(8).ToList(),
                MonthlyStats   = monthly
            });
        }
    }
}
