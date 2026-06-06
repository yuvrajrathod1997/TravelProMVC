using TravelProMVC.Models;

namespace TravelProMVC.Services
{
    public static class DataService
    {
        private static int _custId    = 7;
        private static int _vehId     = 7;
        private static int _drvId     = 6;
        private static int _locId     = 9;
        private static int _bookingId = 7;

        public static List<AppUser> Users { get; } = new()
        {
            new() { Id=1, FullName="System Admin", Username="admin", Password="admin123", Role="Admin",  IsActive=true },
            new() { Id=2, FullName="Demo User",    Username="user",  Password="user123",  Role="User",   IsActive=true }
        };

        public static List<Customer> Customers { get; } = new()
        {
            new() { Id=1, FullName="Arjun Sharma",  Email="arjun@mail.com",  Phone="+91-9876543210", City="Delhi",     IdProofType="Aadhar Card", IdNumber="1234-5678-9012", Address="23 Rajpur Road",   IsActive=true,  CreatedAt=new DateTime(2026,1,15) },
            new() { Id=2, FullName="Priya Singh",   Email="priya@mail.com",  Phone="+91-9876543211", City="Mumbai",    IdProofType="Passport",    IdNumber="P1234567",       Address="45 Marine Drive",  IsActive=true,  CreatedAt=new DateTime(2026,2,3)  },
            new() { Id=3, FullName="Rahul Mehta",   Email="rahul@mail.com",  Phone="+91-9876543212", City="Bangalore", IdProofType="PAN Card",    IdNumber="ABCDE1234F",     Address="12 MG Road",       IsActive=true,  CreatedAt=new DateTime(2026,2,20) },
            new() { Id=4, FullName="Neha Gupta",    Email="neha@mail.com",   Phone="+91-9876543213", City="Pune",      IdProofType="Driving Lic", IdNumber="MH-14-2020",     Address="8 FC Road",        IsActive=false, CreatedAt=new DateTime(2026,3,10) },
            new() { Id=5, FullName="Vikram Nair",   Email="vikram@mail.com", Phone="+91-9876543214", City="Chennai",   IdProofType="Aadhar Card", IdNumber="9876-5432-1098", Address="5 Anna Salai",     IsActive=true,  CreatedAt=new DateTime(2026,3,22) },
            new() { Id=6, FullName="Ananya Reddy",  Email="ananya@mail.com", Phone="+91-9876543215", City="Hyderabad", IdProofType="Passport",    IdNumber="P7654321",       Address="10 Banjara Hills", IsActive=true,  CreatedAt=new DateTime(2026,4,5)  }
        };

        public static List<Driver> Drivers { get; } = new()
        {
            new() { Id=1, FullName="Ramesh Kumar", LicenseNumber="DL-0420110012345", Phone="+91-9876541000", ExperienceYears=8,  LicenseExpiry=new DateTime(2028,12,31), Rating=4.8m, Status=DriverStatus.Active   },
            new() { Id=2, FullName="Suresh Patel", LicenseNumber="GJ-0120090056789", Phone="+91-9876541001", ExperienceYears=12, LicenseExpiry=new DateTime(2027,6,30),  Rating=4.9m, Status=DriverStatus.Active   },
            new() { Id=3, FullName="Vijay Rao",    LicenseNumber="KA-0320150023456", Phone="+91-9876541002", ExperienceYears=5,  LicenseExpiry=new DateTime(2029,3,31),  Rating=4.5m, Status=DriverStatus.OnTrip   },
            new() { Id=4, FullName="Anil Joshi",   LicenseNumber="MH-0220130034567", Phone="+91-9876541003", ExperienceYears=10, LicenseExpiry=new DateTime(2026,9,30),  Rating=4.7m, Status=DriverStatus.Inactive },
            new() { Id=5, FullName="Manoj Tiwari", LicenseNumber="UP-0120180045678", Phone="+91-9876541004", ExperienceYears=3,  LicenseExpiry=new DateTime(2030,1,31),  Rating=4.3m, Status=DriverStatus.Active   }
        };

        public static List<Vehicle> Vehicles { get; } = new()
        {
            new() { Id=1, VehicleNumber="MH-01-AB-1234", VehicleType="Sedan",      Model="Toyota Camry",     Year=2022, Capacity=4,  FuelType="Petrol", HasAC=true,  RatePerKm=1.2m, Status=VehicleStatus.Available,   AssignedDriverId=1 },
            new() { Id=2, VehicleNumber="DL-02-BC-5678", VehicleType="SUV",        Model="Toyota Innova",    Year=2021, Capacity=7,  FuelType="Diesel", HasAC=true,  RatePerKm=1.8m, Status=VehicleStatus.Available,   AssignedDriverId=2 },
            new() { Id=3, VehicleNumber="KA-03-CD-9012", VehicleType="Mini Bus",   Model="Force Traveller",  Year=2020, Capacity=17, FuelType="Diesel", HasAC=true,  RatePerKm=2.5m, Status=VehicleStatus.Booked,      AssignedDriverId=3 },
            new() { Id=4, VehicleNumber="TN-04-DE-3456", VehicleType="Luxury Bus", Model="Volvo B9R",        Year=2023, Capacity=45, FuelType="Diesel", HasAC=true,  RatePerKm=5.0m, Status=VehicleStatus.Maintenance, AssignedDriverId=null },
            new() { Id=5, VehicleNumber="MH-05-EF-7890", VehicleType="Tempo",      Model="Tata Winger",      Year=2021, Capacity=12, FuelType="Diesel", HasAC=false, RatePerKm=2.0m, Status=VehicleStatus.Available,   AssignedDriverId=5 },
            new() { Id=6, VehicleNumber="GJ-06-FG-2345", VehicleType="SUV",        Model="Mahindra Scorpio", Year=2022, Capacity=7,  FuelType="Diesel", HasAC=true,  RatePerKm=1.6m, Status=VehicleStatus.Available,   AssignedDriverId=null }
        };

        public static List<Location> Locations { get; } = new()
        {
            new() { Id=1, Name="New Delhi",  State="Delhi",         Type="Hub",          DistanceFromHub=0,    IsActive=true },
            new() { Id=2, Name="Mumbai",     State="Maharashtra",   Type="Hub",          DistanceFromHub=1400, IsActive=true },
            new() { Id=3, Name="Bangalore",  State="Karnataka",     Type="Hub",          DistanceFromHub=2150, IsActive=true },
            new() { Id=4, Name="Agra",       State="Uttar Pradesh", Type="Stop",         DistanceFromHub=210,  IsActive=true },
            new() { Id=5, Name="Jaipur",     State="Rajasthan",     Type="Stop",         DistanceFromHub=280,  IsActive=true },
            new() { Id=6, Name="Goa",        State="Goa",           Type="Stop",         DistanceFromHub=1900, IsActive=true },
            new() { Id=7, Name="Hyderabad",  State="Telangana",     Type="Hub",          DistanceFromHub=1570, IsActive=true },
            new() { Id=8, Name="Pune",       State="Maharashtra",   Type="Pickup Point", DistanceFromHub=1450, IsActive=true }
        };

        public static List<Booking> Bookings { get; } = new()
        {
            new() { Id=1, BookingCode="BK2026001", CustomerId=1, VehicleId=2, DriverId=1, FromLocId=1, ToLocId=2, TravelDate=new DateTime(2026,6,10), Passengers=4,  Amount=240, Status=BookingStatus.Confirmed,  CreatedAt=new DateTime(2026,6,6), CreatedByUser="admin" },
            new() { Id=2, BookingCode="BK2026002", CustomerId=2, VehicleId=3, DriverId=2, FromLocId=3, ToLocId=6, TravelDate=new DateTime(2026,6,5),  Passengers=12, Amount=180, Status=BookingStatus.Completed,  CreatedAt=new DateTime(2026,6,5), CreatedByUser="admin" },
            new() { Id=3, BookingCode="BK2026003", CustomerId=3, VehicleId=5, DriverId=3, FromLocId=7, ToLocId=8, TravelDate=new DateTime(2026,6,6),  Passengers=6,  Amount=95,  Status=BookingStatus.InTransit,  CreatedAt=new DateTime(2026,6,6), CreatedByUser="admin", SpecialReq="Extra luggage" },
            new() { Id=4, BookingCode="BK2026004", CustomerId=4, VehicleId=1, DriverId=4, FromLocId=8, ToLocId=2, TravelDate=new DateTime(2026,6,4),  Passengers=2,  Amount=60,  Status=BookingStatus.Cancelled,  CreatedAt=new DateTime(2026,6,4), CreatedByUser="admin" },
            new() { Id=5, BookingCode="BK2026005", CustomerId=5, VehicleId=2, DriverId=5, FromLocId=1, ToLocId=4, TravelDate=new DateTime(2026,6,3),  Passengers=4,  Amount=75,  Status=BookingStatus.Completed,  CreatedAt=new DateTime(2026,6,3), CreatedByUser="admin" },
            new() { Id=6, BookingCode="BK2026006", CustomerId=6, VehicleId=6, DriverId=2, FromLocId=2, ToLocId=8, TravelDate=new DateTime(2026,6,12), Passengers=3,  Amount=120, Status=BookingStatus.Confirmed,  CreatedAt=new DateTime(2026,6,6), CreatedByUser="user"  }
        };

        // CUSTOMER
        public static void AddCustomer(Customer c)    { c.Id = _custId++; c.CreatedAt = DateTime.Now; Customers.Add(c); }
        public static void UpdateCustomer(Customer c) { var i = Customers.FindIndex(x => x.Id == c.Id); if (i >= 0) Customers[i] = c; }
        public static void DeleteCustomer(int id)     { var c = Customers.FirstOrDefault(x => x.Id == id); if (c != null) c.IsActive = false; }
        public static Customer? GetCustomer(int id)   => Customers.FirstOrDefault(x => x.Id == id);

        // VEHICLE
        public static void AddVehicle(Vehicle v)    { v.Id = _vehId++; Vehicles.Add(v); }
        public static void UpdateVehicle(Vehicle v) { var i = Vehicles.FindIndex(x => x.Id == v.Id); if (i >= 0) Vehicles[i] = v; }
        public static void DeleteVehicle(int id)    { var v = Vehicles.FirstOrDefault(x => x.Id == id); if (v != null) Vehicles.Remove(v); }
        public static Vehicle? GetVehicle(int id)   => Vehicles.FirstOrDefault(x => x.Id == id);

        // DRIVER
        public static void AddDriver(Driver d)        { d.Id = _drvId++; d.CreatedAt = DateTime.Now; Drivers.Add(d); }
        public static void UpdateDriver(Driver d)     { var i = Drivers.FindIndex(x => x.Id == d.Id); if (i >= 0) Drivers[i] = d; }
        public static void DeactivateDriver(int id)   { var d = Drivers.FirstOrDefault(x => x.Id == id); if (d != null) d.Status = DriverStatus.Inactive; }
        public static Driver? GetDriver(int id)       => Drivers.FirstOrDefault(x => x.Id == id);

        // LOCATION
        public static void AddLocation(Location l)      { l.Id = _locId++; Locations.Add(l); }
        public static void UpdateLocation(Location l)   { var i = Locations.FindIndex(x => x.Id == l.Id); if (i >= 0) Locations[i] = l; }
        public static void DeactivateLocation(int id)   { var l = Locations.FirstOrDefault(x => x.Id == id); if (l != null) l.IsActive = false; }
        public static Location? GetLocation(int id)     => Locations.FirstOrDefault(x => x.Id == id);

        // BOOKING
        public static void AddBooking(Booking b)    { b.Id = _bookingId; b.BookingCode = $"BK{DateTime.Now.Year}{_bookingId:D3}"; b.CreatedAt = DateTime.Now; _bookingId++; Bookings.Add(b); }
        public static void UpdateBooking(Booking b) { var i = Bookings.FindIndex(x => x.Id == b.Id); if (i >= 0) Bookings[i] = b; }
        public static void DeleteBooking(int id)    { var b = Bookings.FirstOrDefault(x => x.Id == id); if (b != null) Bookings.Remove(b); }
        public static Booking? GetBooking(int id)   => Bookings.FirstOrDefault(x => x.Id == id);

        // HELPERS
        public static string CustomerName(int id)  => Customers.FirstOrDefault(x => x.Id == id)?.FullName ?? "—";
        public static string VehicleInfo(int id)   => Vehicles.FirstOrDefault(x => x.Id == id)?.VehicleNumber ?? "—";
        public static string VehicleType(int id)   => Vehicles.FirstOrDefault(x => x.Id == id)?.VehicleType ?? "—";
        public static string DriverName(int id)    => Drivers.FirstOrDefault(x => x.Id == id)?.FullName ?? "—";
        public static string LocationName(int id)  => Locations.FirstOrDefault(x => x.Id == id)?.Name ?? "—";
        public static int    CustomerBookings(int cid) => Bookings.Count(b => b.CustomerId == cid);
        public static string DriverVehicle(int driverId) { var v = Vehicles.FirstOrDefault(x => x.AssignedDriverId == driverId); return v?.VehicleNumber ?? "—"; }
    }
}
