using System.ComponentModel.DataAnnotations;
using TravelProMVC.Models;

namespace TravelProMVC.ViewModels
{
    public class LoginVM
    {
        [Required] public string Username { get; set; } = "";
        [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
        public string? ReturnUrl { get; set; }
    }

    public class DashboardVM
    {
        public int     TotalBookings  { get; set; }
        public int     ActiveVehicles { get; set; }
        public decimal TotalRevenue   { get; set; }
        public int     TotalCustomers { get; set; }
        public int     BookingsToday  { get; set; }
        public int     ActiveDrivers  { get; set; }
        public List<Booking>       RecentBookings { get; set; } = new();
        public List<MonthlyStatVM> MonthlyStats   { get; set; } = new();
    }

    public class MonthlyStatVM
    {
        public string  Month   { get; set; } = "";
        public int     Count   { get; set; }
        public decimal Revenue { get; set; }
    }

    public class CustomerIndexVM  { public List<Customer>  Customers  { get; set; } = new(); public string? SearchTerm { get; set; } }
    public class DriverIndexVM    { public List<Driver>    Drivers    { get; set; } = new(); public string? SearchTerm { get; set; } }
    public class LocationIndexVM  { public List<Location>  Locations  { get; set; } = new(); public string? SearchTerm { get; set; } }

    public class VehicleIndexVM
    {
        public List<Vehicle> Vehicles     { get; set; } = new();
        public string?       SearchTerm   { get; set; }
        public string?       FilterType   { get; set; }
        public string?       FilterStatus { get; set; }
    }

    public class VehicleFormVM { public Vehicle Vehicle { get; set; } = new(); public List<Driver> Drivers { get; set; } = new(); }

    public class BookingIndexVM
    {
        public List<Booking> Bookings     { get; set; } = new();
        public string?       SearchTerm   { get; set; }
        public string?       FilterStatus { get; set; }
    }

    public class BookingFormVM
    {
        public Booking        Booking   { get; set; } = new();
        public List<Customer> Customers { get; set; } = new();
        public List<Vehicle>  Vehicles  { get; set; } = new();
        public List<Driver>   Drivers   { get; set; } = new();
        public List<Location> Locations { get; set; } = new();
    }

    public class DriverSummaryVM
    {
        public List<DriverRowVM> Rows        { get; set; } = new();
        public int     TotalActive           { get; set; }
        public int     OnTrip                { get; set; }
        public decimal AvgRating             { get; set; }
        public int     TotalTrips            { get; set; }
    }

    public class DriverRowVM
    {
        public Driver  Driver          { get; set; } = null!;
        public string  AssignedVehicle { get; set; } = "—";
        public int     TotalTrips      { get; set; }
        public int     TripsThisMonth  { get; set; }
        public decimal Revenue         { get; set; }
    }

    public class BookingSummaryVM
    {
        public int     Total      { get; set; }
        public int     Completed  { get; set; }
        public int     Cancelled  { get; set; }
        public decimal Revenue    { get; set; }
        public List<MonthlyStatVM> Monthly  { get; set; } = new();
        public List<RouteStatVM>   Routes   { get; set; } = new();
        public List<VehTypeStatVM> VehTypes { get; set; } = new();
    }

    public class RouteStatVM   { public string Route { get; set; } = ""; public int Count { get; set; } public decimal Revenue { get; set; } public decimal AvgFare { get; set; } }
    public class VehTypeStatVM { public string Type  { get; set; } = ""; public int Count { get; set; } public decimal Revenue { get; set; } }

    public class UserBookingVM
    {
        public Booking        NewBooking { get; set; } = new();
        public List<Booking>  MyBookings { get; set; } = new();
        public List<Location> Locations  { get; set; } = new();
        public List<Vehicle>  Vehicles   { get; set; } = new();
        public List<Driver>   Drivers    { get; set; } = new();
        public List<Customer> Customers  { get; set; } = new();
    }

    public class SearchVehicleVM
    {
        public string?       FilterType  { get; set; }
        public int?          MinCapacity { get; set; }
        public string?       FilterAC    { get; set; }
        public string?       SortBy      { get; set; }
        public List<Vehicle> Results     { get; set; } = new();
        public List<Driver>  Drivers     { get; set; } = new();
    }
}
