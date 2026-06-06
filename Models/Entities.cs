using System.ComponentModel.DataAnnotations;

namespace TravelProMVC.Models
{
    public enum VehicleStatus  { Available, Booked, Maintenance }
    public enum DriverStatus   { Active, OnTrip, Inactive }
    public enum BookingStatus  { Confirmed, InTransit, Completed, Cancelled }

    public class AppUser
    {
        public int    Id       { get; set; }
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role     { get; set; } = "User";
        public bool   IsActive { get; set; } = true;
    }

    public class Customer
    {
        public int    Id          { get; set; }
        [Required(ErrorMessage = "Full name is required")]
        [Display(Name = "Full Name")]
        public string FullName    { get; set; } = "";
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email       { get; set; } = "";
        [Required(ErrorMessage = "Phone is required")]
        public string Phone       { get; set; } = "";
        public string Address     { get; set; } = "";
        public string City        { get; set; } = "";
        [Display(Name = "ID Proof Type")]
        public string IdProofType { get; set; } = "";
        [Display(Name = "ID Number")]
        public string IdNumber    { get; set; } = "";
        public bool     IsActive  { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class Vehicle
    {
        public int    Id              { get; set; }
        [Required(ErrorMessage = "Vehicle number is required")]
        [Display(Name = "Vehicle Number")]
        public string VehicleNumber   { get; set; } = "";
        [Required(ErrorMessage = "Type is required")]
        [Display(Name = "Vehicle Type")]
        public string VehicleType     { get; set; } = "";
        [Required(ErrorMessage = "Model is required")]
        public string Model           { get; set; } = "";
        public int    Year            { get; set; } = DateTime.Now.Year;
        public int    Capacity        { get; set; } = 4;
        [Display(Name = "Fuel Type")]
        public string FuelType        { get; set; } = "Diesel";
        [Display(Name = "Has AC")]
        public bool   HasAC           { get; set; } = true;
        [Display(Name = "Rate per km ($)")]
        public decimal RatePerKm      { get; set; }
        public VehicleStatus Status   { get; set; } = VehicleStatus.Available;
        public int? AssignedDriverId  { get; set; }
    }

    public class Driver
    {
        public int    Id              { get; set; }
        [Required(ErrorMessage = "Full name is required")]
        [Display(Name = "Full Name")]
        public string FullName        { get; set; } = "";
        [Required(ErrorMessage = "License number is required")]
        [Display(Name = "License Number")]
        public string LicenseNumber   { get; set; } = "";
        [Required(ErrorMessage = "Phone is required")]
        public string Phone           { get; set; } = "";
        [Display(Name = "Experience (yrs)")]
        public int    ExperienceYears { get; set; }
        [Display(Name = "License Expiry")]
        public DateTime LicenseExpiry { get; set; } = DateTime.Now.AddYears(5);
        [Range(0, 5)]
        public decimal Rating         { get; set; } = 0;
        public DriverStatus Status    { get; set; } = DriverStatus.Active;
        public DateTime CreatedAt     { get; set; } = DateTime.Now;
    }

    public class Location
    {
        public int    Id              { get; set; }
        [Required(ErrorMessage = "Location name is required")]
        [Display(Name = "Location Name")]
        public string Name            { get; set; } = "";
        [Required(ErrorMessage = "State is required")]
        public string State           { get; set; } = "";
        public string Type            { get; set; } = "Stop";
        public int    DistanceFromHub { get; set; }
        public bool   IsActive        { get; set; } = true;
    }

    public class Booking
    {
        public int    Id             { get; set; }
        public string BookingCode    { get; set; } = "";
        [Required] public int CustomerId { get; set; }
        [Required] public int VehicleId  { get; set; }
        [Required] public int DriverId   { get; set; }
        [Required] public int FromLocId  { get; set; }
        [Required] public int ToLocId    { get; set; }
        [Required]
        [Display(Name = "Travel Date")]
        public DateTime TravelDate   { get; set; }
        [Display(Name = "Return Date")]
        public DateTime? ReturnDate  { get; set; }
        [Range(1, 100)]
        public int Passengers        { get; set; } = 1;
        public decimal Amount        { get; set; }
        public string? SpecialReq    { get; set; }
        public BookingStatus Status  { get; set; } = BookingStatus.Confirmed;
        public DateTime CreatedAt    { get; set; } = DateTime.Now;
        public string? CreatedByUser { get; set; }
    }
}
