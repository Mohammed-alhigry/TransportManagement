using System;
using System.Collections.Generic;
using TransportManagement.Models;

namespace TransportManagement.Data
{
    /// <summary>
    /// Singleton service layer — delegates all DB work to DatabaseHelper.
    /// Falls back to dummy data if no DB connection is available.
    /// </summary>
    public class DataService
    {
        private static DataService? _instance;
        public static DataService Instance => _instance ??= new DataService();

        public bool IsConnected { get; private set; }

        private DataService()
        {
            IsConnected = DatabaseHelper.TestConnection();
        }

        // ── Auth ────────────────────────────────────────────────────────────
        public User? Authenticate(string username, string password)
        {
            if (!IsConnected) return AuthenticateDummy(username, password);
            try
            {
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(DatabaseHelper.ConnectionString);
                conn.Open();
                using var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                    "SELECT Id, Username, FullName, Role, IsActive FROM Users WHERE Username=@u AND PasswordHash=@p AND IsActive=1",
                    conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password); // hash in production
                using var r = cmd.ExecuteReader();
                if (r.Read())
                    return new User
                    {
                        Id       = Convert.ToInt32(r["Id"]),
                        Username = r["Username"].ToString() ?? "",
                        FullName = r["FullName"].ToString() ?? "",
                        Role     = (UserRole)Convert.ToInt32(r["Role"]),
                        IsActive = Convert.ToBoolean(r["IsActive"])
                    };
            }
            catch { }
            return null;
        }

        private static User? AuthenticateDummy(string u, string p)
        {
            if (u == "admin" && p == "admin")
                return new User { Id = 1, Username = "admin", FullName = "مدير النظام", Role = UserRole.Admin };
            if (u == "user" && p == "user")
                return new User { Id = 2, Username = "user", FullName = "مستخدم عادي", Role = UserRole.User };
            return null;
        }

        // ── Dashboard ───────────────────────────────────────────────────────
        public DashboardStats GetDashboardStats()
        {
            if (!IsConnected) return GetDummyStats();
            try
            {
                var s = DatabaseHelper.GetFullDashboard();
                // Monthly revenue from view
                var monthly = DatabaseHelper.GetMonthlyRevenueByRoute();
                var revenueDict = new Dictionary<string, double>();
                foreach (var row in monthly)
                {
                    string key = $"{row.Month}/{row.Year}";
                    if (!revenueDict.ContainsKey(key)) revenueDict[key] = 0;
                    revenueDict[key] += row.Revenue;
                }
                foreach (var kv in revenueDict)
                    s.MonthlyRevenue.Add((kv.Key, kv.Value));

                // Top routes
                var routes = DatabaseHelper.GetRouteSummary();
                routes.Sort((a, b) => b.TotalTrips.CompareTo(a.TotalTrips));
                foreach (var rt in routes)
                    s.TopRoutes.Add((rt.Name, rt.TotalTrips));
                return s;
            }
            catch { return GetDummyStats(); }
        }

        private static DashboardStats GetDummyStats() => new()
        {
            TotalBuses = 3, ActiveBuses = 2, TotalDrivers = 2, ActiveDrivers = 1,
            TotalRoutes = 3, TotalTripsToday = 45, TotalTripsThisMonth = 1250,
            TotalRevenueToday = 5400, TotalRevenueThisMonth = 150000,
            MonthlyRevenue = new() { ("يناير",120000),("فبراير",135000),("مارس",142000),("أبريل",150000) },
            TopRoutes = new() { ("الرياض-جدة",350),("مكة-المدينة",420),("الدمام-الرياض",280) }
        };

        // ── Buses ───────────────────────────────────────────────────────────
        public List<Bus> GetBuses(string? keyword = null, int? status = null, int? officeId = null)
        {
            if (!IsConnected) return GetDummyBuses();
            try   { return DatabaseHelper.SearchBuses(keyword, status, officeId); }
            catch { return GetDummyBuses(); }
        }

        public int AddBus(Bus b)
        {
            if (!IsConnected) return 0;
            return DatabaseHelper.AddBus(b.PlateNumber, b.Model, b.Brand, b.Year, b.Capacity, b.OfficeId == 0 ? 1 : b.OfficeId, b.Notes);
        }

        public void UpdateBus(Bus b)
        {
            if (!IsConnected) return;
            DatabaseHelper.UpdateBus(b);
        }

        public void DeleteBus(int id)
        {
            if (!IsConnected) return;
            DatabaseHelper.DeleteBus(id);
        }

        public bool IsBusAvailable(int busId)
        {
            if (!IsConnected) return true;
            try { return DatabaseHelper.IsBusAvailable(busId); }
            catch { return true; }
        }

        public double GetBusUtilization(int busId)
        {
            if (!IsConnected) return 0;
            try { return DatabaseHelper.GetBusUtilization(busId); }
            catch { return 0; }
        }

        private static List<Bus> GetDummyBuses() => new()
        {
            new Bus { Id=1, PlateNumber="ABC-123", Brand="Mercedes", Model="Travego", Year=2022, Capacity=50, Status=BusStatus.Active,   TotalTrips=150, TotalRevenue=45000 },
            new Bus { Id=2, PlateNumber="XYZ-987", Brand="Volvo",    Model="9900",    Year=2021, Capacity=45, Status=BusStatus.Maintenance,TotalTrips=120, TotalRevenue=36000 },
            new Bus { Id=3, PlateNumber="LMN-456", Brand="Scania",   Model="Touring", Year=2023, Capacity=55, Status=BusStatus.Active,   TotalTrips=80,  TotalRevenue=28000 }
        };

        // ── Drivers ─────────────────────────────────────────────────────────
        public List<Driver> GetDrivers(string? keyword = null, int? status = null, int? officeId = null)
        {
            if (!IsConnected) return GetDummyDrivers();
            try   { return DatabaseHelper.SearchDrivers(keyword, status, officeId); }
            catch { return GetDummyDrivers(); }
        }

        public int AddDriver(Driver d)
        {
            if (!IsConnected) return 0;
            return DatabaseHelper.AddDriver(d.FullName, d.NationalId, d.LicenseNumber, d.Phone, d.BirthDate, d.OfficeId == 0 ? 1 : d.OfficeId, d.Notes);
        }

        public void UpdateDriver(Driver d)
        {
            if (!IsConnected) return;
            DatabaseHelper.UpdateDriver(d);
        }

        public void DeleteDriver(int id)
        {
            if (!IsConnected) return;
            DatabaseHelper.DeleteDriver(id);
        }

        public void AssignDriverToBus(int driverId, int busId)
        {
            if (!IsConnected) return;
            DatabaseHelper.AssignDriverToBus(driverId, busId);
        }

        public string GetDriverRatingLabel(double rating)
        {
            if (!IsConnected) return rating >= 4.5 ? "ممتاز" : "جيد";
            try { return DatabaseHelper.GetDriverRatingLabel(rating); }
            catch { return ""; }
        }

        public double GetDriverRevenue(int driverId)
        {
            if (!IsConnected) return 0;
            try { return DatabaseHelper.GetDriverRevenue(driverId); }
            catch { return 0; }
        }

        private static List<Driver> GetDummyDrivers() => new()
        {
            new Driver { Id=1, FullName="أحمد محمد",   Phone="0501234567", LicenseNumber="L123456", Status=DriverStatus.Active,  Rating=4.8, TotalTrips=150 },
            new Driver { Id=2, FullName="خالد عبدالله", Phone="0507654321", LicenseNumber="L654321", Status=DriverStatus.OnLeave, Rating=4.5, TotalTrips=100 }
        };

        // ── Routes ──────────────────────────────────────────────────────────
        public List<Route> GetRoutes()
        {
            if (!IsConnected) return GetDummyRoutes();
            try   { return DatabaseHelper.GetRouteSummary(); }
            catch { return GetDummyRoutes(); }
        }

        public double GetRouteRevenue(int routeId)
        {
            if (!IsConnected) return 0;
            try { return DatabaseHelper.GetTotalRevenueByRoute(routeId); }
            catch { return 0; }
        }

        public int GetRouteTicketCount(int routeId)
        {
            if (!IsConnected) return 0;
            try { return DatabaseHelper.GetTicketCountByRoute(routeId); }
            catch { return 0; }
        }

        private static List<Route> GetDummyRoutes() => new()
        {
            new Route { Id=1, Name="الرياض - جدة",    Code="R-JED-01", StartStation="محطة الرياض",  EndStation="محطة جدة",     Distance=950, BasePrice=150, IsActive=true, TotalTrips=350, TotalRevenue=52500 },
            new Route { Id=2, Name="مكة - المدينة",   Code="M-MAD-02", StartStation="محطة مكة",     EndStation="محطة المدينة", Distance=450, BasePrice=80,  IsActive=true, TotalTrips=420, TotalRevenue=33600 },
            new Route { Id=3, Name="الدمام - الرياض", Code="D-RYD-03", StartStation="محطة الدمام",  EndStation="محطة الرياض",  Distance=400, BasePrice=75,  IsActive=true, TotalTrips=280, TotalRevenue=21000 }
        };

        // ── Trips ───────────────────────────────────────────────────────────
        public List<Trip> GetTrips()
        {
            if (!IsConnected) return GetDummyTrips();
            try   { return DatabaseHelper.GetTripDetails(); }
            catch { return GetDummyTrips(); }
        }

        public List<Trip> GetTodayTrips()
        {
            if (!IsConnected) return GetDummyTrips();
            try   { return DatabaseHelper.GetTodayTrips(); }
            catch { return GetDummyTrips(); }
        }

        public int AddTrip(int routeId, int busId, int driverId, DateTime departure)
        {
            if (!IsConnected) return 0;
            return DatabaseHelper.AddTrip(routeId, busId, driverId, departure);
        }

        public void CompleteTrip(int tripId, DateTime arrival, int passengers, double revenue)
        {
            if (!IsConnected) return;
            DatabaseHelper.CompleteTrip(tripId, arrival, passengers, revenue);
        }

        private static List<Trip> GetDummyTrips() => new()
        {
            new Trip { Id=1, RouteName="الرياض - جدة",    BusPlate="ABC-123", DriverName="أحمد محمد",   DepartureTime=DateTime.Now.AddHours(-2), Status=TripStatus.InProgress, PassengerCount=40, Revenue=6000 },
            new Trip { Id=2, RouteName="مكة - المدينة",   BusPlate="XYZ-987", DriverName="خالد عبدالله", DepartureTime=DateTime.Now.AddDays(-1),  Status=TripStatus.Completed,  PassengerCount=45, Revenue=3600 },
            new Trip { Id=3, RouteName="الدمام - الرياض", BusPlate="LMN-456", DriverName="أحمد محمد",   DepartureTime=DateTime.Now.AddHours(5),  Status=TripStatus.Scheduled,  PassengerCount=20, Revenue=1500 }
        };

        // ── Tickets ─────────────────────────────────────────────────────────
        public List<Ticket> GetTickets()
        {
            if (!IsConnected) return GetDummyTickets();
            try   { return DatabaseHelper.GetTicketDetails(); }
            catch { return GetDummyTickets(); }
        }

        public (int Id, string Number) IssueTicket(string passenger, int routeId, int type, double price)
        {
            if (!IsConnected) return (0, "");
            return DatabaseHelper.IssueTicket(passenger, routeId, type, price);
        }

        private static List<Ticket> GetDummyTickets() => new()
        {
            new Ticket { Id=1, TicketNumber="TKT-1001", Type=TicketType.Single,  RouteId=1, RouteName="الرياض - جدة",    Price=150,  IssuedAt=DateTime.Now.AddDays(-1), PassengerName="محمد العبدالله", IsUsed=true  },
            new Ticket { Id=2, TicketNumber="TKT-1002", Type=TicketType.Monthly, RouteId=2, RouteName="مكة - المدينة",   Price=2000, IssuedAt=DateTime.Now,            PassengerName="علي السالم",     IsUsed=false },
            new Ticket { Id=3, TicketNumber="TKT-1003", Type=TicketType.Student, RouteId=3, RouteName="الدمام - الرياض", Price=50,   IssuedAt=DateTime.Now,            PassengerName="سالم فهد",       IsUsed=false }
        };

        // ── Offices ─────────────────────────────────────────────────────────
        public List<Office> GetOffices()
        {
            if (!IsConnected) return GetDummyOffices();
            try
            {
                var list = new List<Office>();
                using var conn = new Microsoft.Data.SqlClient.SqlConnection(DatabaseHelper.ConnectionString);
                conn.Open();
                using var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                    @"SELECT o.*, 
                      (SELECT COUNT(*) FROM Buses   WHERE OfficeId=o.Id) AS BusCount,
                      (SELECT COUNT(*) FROM Drivers WHERE OfficeId=o.Id) AS DriverCount
                      FROM Offices o WHERE o.IsActive=1", conn);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    list.Add(new Office
                    {
                        Id          = Convert.ToInt32(r["Id"]),
                        Name        = r["Name"].ToString() ?? "",
                        Address     = r["Address"].ToString() ?? "",
                        Phone       = r["Phone"].ToString() ?? "",
                        Email       = r["Email"].ToString() ?? "",
                        Manager     = r["Manager"].ToString() ?? "",
                        IsActive    = Convert.ToBoolean(r["IsActive"]),
                        BusCount    = Convert.ToInt32(r["BusCount"]),
                        DriverCount = Convert.ToInt32(r["DriverCount"])
                    });
                return list;
            }
            catch { return GetDummyOffices(); }
        }

        private static List<Office> GetDummyOffices() => new()
        {
            new Office { Id=1, Name="الفرع الرئيسي - الرياض", Address="طريق الملك فهد، الرياض",  Phone="0112345678", Email="riyadh@transport.com",  Manager="سعود العتيبي", IsActive=true, BusCount=50, DriverCount=60 },
            new Office { Id=2, Name="فرع الغربية - جدة",       Address="طريق المدينة، جدة",       Phone="0123456789", Email="jeddah@transport.com",   Manager="عمر الغامدي",  IsActive=true, BusCount=40, DriverCount=45 },
            new Office { Id=3, Name="فرع الشرقية - الدمام",    Address="طريق الملك عبدالعزيز، الدمام", Phone="0134567890", Email="dammam@transport.com", Manager="محمد الدوسري", IsActive=true, BusCount=30, DriverCount=35 }
        };

        // ── Notifications ───────────────────────────────────────────────────
        public List<Notification> GetUnreadNotifications()
        {
            if (!IsConnected) return new();
            try   { return DatabaseHelper.GetUnreadNotifications(); }
            catch { return new(); }
        }

        public int MarkNotificationsRead()
        {
            if (!IsConnected) return 0;
            try   { return DatabaseHelper.MarkNotificationsRead(); }
            catch { return 0; }
        }
    }
}
