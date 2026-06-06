using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelProMVC.Models;
using TravelProMVC.Services;
using TravelProMVC.ViewModels;

namespace TravelProMVC.Controllers
{
    // ── VEHICLE ──────────────────────────────────────────
    [Authorize(Roles = "Admin")]
    public class VehicleController : Controller
    {
        public IActionResult Index(string? search, string? filterType, string? filterStatus)
        {
            var list = DataService.Vehicles.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
                list = list.Where(v => v.VehicleNumber.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                       v.Model.Contains(search,         StringComparison.OrdinalIgnoreCase) ||
                                       v.VehicleType.Contains(search,   StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrWhiteSpace(filterType))
                list = list.Where(v => v.VehicleType == filterType);
            if (!string.IsNullOrWhiteSpace(filterStatus) && Enum.TryParse<VehicleStatus>(filterStatus, out var st))
                list = list.Where(v => v.Status == st);
            return View(new VehicleIndexVM { Vehicles = list.ToList(), SearchTerm = search, FilterType = filterType, FilterStatus = filterStatus });
        }

        public IActionResult Create() =>
            View(new VehicleFormVM { Drivers = DataService.Drivers.Where(d => d.Status != DriverStatus.Inactive).ToList() });

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(Vehicle newVehicle)
        {
            ModelState.Remove("AssignedDriverId");
            if (!ModelState.IsValid)
                return View(new VehicleFormVM { Vehicle = newVehicle, Drivers = DataService.Drivers.ToList() });
            DataService.AddVehicle(newVehicle);
            TempData["Success"] = "Vehicle added.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var v = DataService.GetVehicle(id);
            if (v == null) return NotFound();
            return View(new VehicleFormVM { Vehicle = v, Drivers = DataService.Drivers.ToList() });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(Vehicle updatedVehicle)
        {
            ModelState.Remove("AssignedDriverId");
            if (!ModelState.IsValid)
                return View(new VehicleFormVM { Vehicle = updatedVehicle, Drivers = DataService.Drivers.ToList() });
            DataService.UpdateVehicle(updatedVehicle);
            TempData["Success"] = "Vehicle updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            DataService.DeleteVehicle(id);
            TempData["Success"] = "Vehicle removed.";
            return RedirectToAction(nameof(Index));
        }
    }

    // ── DRIVER ───────────────────────────────────────────
    [Authorize(Roles = "Admin")]
    public class DriverController : Controller
    {
        public IActionResult Index(string? search)
        {
            var list = DataService.Drivers.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
                list = list.Where(d => d.FullName.Contains(search,      StringComparison.OrdinalIgnoreCase) ||
                                       d.LicenseNumber.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                       d.Phone.Contains(search,         StringComparison.OrdinalIgnoreCase));
            return View(new DriverIndexVM { Drivers = list.ToList(), SearchTerm = search });
        }

        public IActionResult Create() => View(new Driver());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(Driver newDriver)
        {
            if (!ModelState.IsValid) return View(newDriver);
            DataService.AddDriver(newDriver);
            TempData["Success"] = "Driver added.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var d = DataService.GetDriver(id);
            if (d == null) return NotFound();
            return View(d);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(Driver updatedDriver)
        {
            if (!ModelState.IsValid) return View(updatedDriver);
            DataService.UpdateDriver(updatedDriver);
            TempData["Success"] = "Driver updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            DataService.DeactivateDriver(id);
            TempData["Success"] = "Driver deactivated.";
            return RedirectToAction(nameof(Index));
        }
    }

    // ── LOCATION ─────────────────────────────────────────
    [Authorize(Roles = "Admin")]
    public class LocationController : Controller
    {
        public IActionResult Index(string? search)
        {
            var list = DataService.Locations.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(search))
                list = list.Where(l => l.Name.Contains(search,  StringComparison.OrdinalIgnoreCase) ||
                                       l.State.Contains(search, StringComparison.OrdinalIgnoreCase));
            return View(new LocationIndexVM { Locations = list.ToList(), SearchTerm = search });
        }

        public IActionResult Create() => View(new Location());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(Location newLocation)
        {
            if (!ModelState.IsValid) return View(newLocation);
            DataService.AddLocation(newLocation);
            TempData["Success"] = "Location added.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var l = DataService.GetLocation(id);
            if (l == null) return NotFound();
            return View(l);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(Location updatedLocation)
        {
            if (!ModelState.IsValid) return View(updatedLocation);
            DataService.UpdateLocation(updatedLocation);
            TempData["Success"] = "Location updated.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            DataService.DeactivateLocation(id);
            TempData["Success"] = "Location deactivated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
