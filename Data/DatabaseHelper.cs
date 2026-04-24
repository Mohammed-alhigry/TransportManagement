using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using TransportManagement.Models;

namespace TransportManagement.Data
{
    /// <summary>
    /// Handles all SQL Server database operations:
    /// Stored Procedures, Functions, Views, Triggers.
    /// </summary>
    public static class DatabaseHelper
    {
        // ── Change this connection string to match your SQL Server ──────────
        public static string ConnectionString { get; set; } =
            @"Server=.\SQLEXPRESS;Database=TransportDB;Integrated Security=True;TrustServerCertificate=True;";

        // ════════════════════════════════════════════════════════════════════
        // LOW-LEVEL HELPERS
        // ════════════════════════════════════════════════════════════════════

        private static SqlConnection OpenConnection()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        private static SqlCommand BuildSP(SqlConnection conn, string spName, params (string name, object? val)[] parms)
        {
            var cmd = new SqlCommand(spName, conn) { CommandType = CommandType.StoredProcedure };
            foreach (var (name, val) in parms)
                cmd.Parameters.AddWithValue(name, val ?? DBNull.Value);
            return cmd;
        }

        private static SqlCommand BuildSQL(SqlConnection conn, string sql, params (string name, object? val)[] parms)
        {
            var cmd = new SqlCommand(sql, conn) { CommandType = CommandType.Text };
            foreach (var (name, val) in parms)
                cmd.Parameters.AddWithValue(name, val ?? DBNull.Value);
            return cmd;
        }

        private static T? Read<T>(IDataRecord r, string col)
        {
            int idx = r.GetOrdinal(col);
            return r.IsDBNull(idx) ? default : (T)Convert.ChangeType(r.GetValue(idx), typeof(T));
        }

        // ════════════════════════════════════════════════════════════════════
        // VIEWS
        // ════════════════════════════════════════════════════════════════════

        /// <summary>vw_ActiveBuses - active buses with office and driver info</summary>
        public static List<Bus> GetActiveBuses()
        {
            var list = new List<Bus>();
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn, "SELECT * FROM vw_ActiveBuses");
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Bus
                {
                    Id           = Read<int>(r, "Id"),
                    PlateNumber  = Read<string>(r, "PlateNumber") ?? "",
                    Brand        = Read<string>(r, "Brand") ?? "",
                    Model        = Read<string>(r, "Model") ?? "",
                    Capacity     = Read<int>(r, "Capacity"),
                    OfficeName   = Read<string>(r, "OfficeName") ?? "",
                    AssignedDriverName = Read<string>(r, "DriverName") ?? ""
                });
            return list;
        }

        /// <summary>vw_TripDetails - trips joined with route, bus, driver</summary>
        public static List<Trip> GetTripDetails()
        {
            var list = new List<Trip>();
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn, "SELECT * FROM vw_TripDetails");
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Trip
                {
                    Id            = Read<int>(r, "Id"),
                    RouteName     = Read<string>(r, "RouteName") ?? "",
                    BusPlate      = Read<string>(r, "BusPlate") ?? "",
                    DriverName    = Read<string>(r, "DriverName") ?? "",
                    DepartureTime = Read<DateTime>(r, "DepartureTime"),
                    ArrivalTime   = r.IsDBNull(r.GetOrdinal("ArrivalTime")) ? null : r.GetDateTime(r.GetOrdinal("ArrivalTime")),
                    Status        = (TripStatus)Read<int>(r, "Status"),
                    PassengerCount = Read<int>(r, "PassengerCount"),
                    Revenue       = Read<double>(r, "Revenue")
                });
            return list;
        }

        /// <summary>vw_DriverDetails - drivers with bus and office info</summary>
        public static List<Driver> GetDriverDetails()
        {
            var list = new List<Driver>();
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn, "SELECT * FROM vw_DriverDetails");
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Driver
                {
                    Id              = Read<int>(r, "Id"),
                    FullName        = Read<string>(r, "FullName") ?? "",
                    NationalId      = Read<string>(r, "NationalId") ?? "",
                    LicenseNumber   = Read<string>(r, "LicenseNumber") ?? "",
                    Phone           = Read<string>(r, "Phone") ?? "",
                    Status          = (DriverStatus)Read<int>(r, "Status"),
                    TotalTrips      = Read<int>(r, "TotalTrips"),
                    Rating          = Read<double>(r, "Rating"),
                    AssignedBusPlate = Read<string>(r, "AssignedBusPlate") ?? "",
                    OfficeName      = Read<string>(r, "OfficeName") ?? ""
                });
            return list;
        }

        /// <summary>vw_RouteSummary - routes with aggregated stats</summary>
        public static List<Route> GetRouteSummary()
        {
            var list = new List<Route>();
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn, "SELECT * FROM vw_RouteSummary");
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Route
                {
                    Id               = Read<int>(r, "Id"),
                    Name             = Read<string>(r, "RouteName") ?? "",
                    Code             = Read<string>(r, "Code") ?? "",
                    StartStation     = Read<string>(r, "StartStation") ?? "",
                    EndStation       = Read<string>(r, "EndStation") ?? "",
                    Distance         = Read<double>(r, "Distance"),
                    BasePrice        = Read<double>(r, "BasePrice"),
                    IsActive         = Read<bool>(r, "IsActive"),
                    TotalTrips       = Read<int>(r, "TotalTrips"),
                    TotalRevenue     = Read<double>(r, "TotalRevenue")
                });
            return list;
        }

        /// <summary>vw_TicketDetails - tickets with route info</summary>
        public static List<Ticket> GetTicketDetails()
        {
            var list = new List<Ticket>();
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn, "SELECT * FROM vw_TicketDetails");
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Ticket
                {
                    Id            = Read<int>(r, "Id"),
                    TicketNumber  = Read<string>(r, "TicketNumber") ?? "",
                    PassengerName = Read<string>(r, "PassengerName") ?? "",
                    Price         = Read<double>(r, "Price"),
                    IssuedAt      = Read<DateTime>(r, "IssuedAt"),
                    ValidUntil    = r.IsDBNull(r.GetOrdinal("ValidUntil")) ? null : r.GetDateTime(r.GetOrdinal("ValidUntil")),
                    IsUsed        = Read<bool>(r, "IsUsed"),
                    Type          = (TicketType)Read<int>(r, "Type"),
                    RouteName     = Read<string>(r, "RouteName") ?? ""
                });
            return list;
        }

        /// <summary>vw_TodayTrips - only today's trips</summary>
        public static List<Trip> GetTodayTrips()
        {
            var list = new List<Trip>();
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn, "SELECT * FROM vw_TodayTrips");
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Trip
                {
                    Id             = Read<int>(r, "Id"),
                    RouteName      = Read<string>(r, "RouteName") ?? "",
                    BusPlate       = Read<string>(r, "BusPlate") ?? "",
                    DriverName     = Read<string>(r, "DriverName") ?? "",
                    DepartureTime  = Read<DateTime>(r, "DepartureTime"),
                    Status         = (TripStatus)Read<int>(r, "Status"),
                    PassengerCount = Read<int>(r, "PassengerCount"),
                    Revenue        = Read<double>(r, "Revenue")
                });
            return list;
        }

        /// <summary>vw_MonthlyRevenueByRoute - monthly revenue grouped by route</summary>
        public static List<(string Route, int Month, int Year, int Trips, double Revenue)> GetMonthlyRevenueByRoute()
        {
            var list = new List<(string, int, int, int, double)>();
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn, "SELECT * FROM vw_MonthlyRevenueByRoute ORDER BY TripYear, TripMonth");
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add((
                    Read<string>(r, "RouteName") ?? "",
                    Read<int>(r, "TripMonth"),
                    Read<int>(r, "TripYear"),
                    Read<int>(r, "TripCount"),
                    Read<double>(r, "MonthlyRevenue")
                ));
            return list;
        }

        // ════════════════════════════════════════════════════════════════════
        // FUNCTIONS (called as scalar SQL expressions)
        // ════════════════════════════════════════════════════════════════════

        /// <summary>fn_GetTotalRevenueByRoute(@RouteId)</summary>
        public static double GetTotalRevenueByRoute(int routeId)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn,
                "SELECT dbo.fn_GetTotalRevenueByRoute(@RouteId)",
                ("@RouteId", routeId));
            return Convert.ToDouble(cmd.ExecuteScalar() ?? 0);
        }

        /// <summary>fn_GetActiveDriversCount()</summary>
        public static int GetActiveDriversCount()
        {
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn, "SELECT dbo.fn_GetActiveDriversCount()");
            return Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
        }

        /// <summary>fn_GetTicketCountByRoute(@RouteId)</summary>
        public static int GetTicketCountByRoute(int routeId)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn,
                "SELECT dbo.fn_GetTicketCountByRoute(@RouteId)",
                ("@RouteId", routeId));
            return Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
        }

        /// <summary>fn_GetDriverRatingLabel(@Rating) → Arabic label</summary>
        public static string GetDriverRatingLabel(double rating)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn,
                "SELECT dbo.fn_GetDriverRatingLabel(@Rating)",
                ("@Rating", rating));
            return cmd.ExecuteScalar()?.ToString() ?? "";
        }

        /// <summary>fn_IsBusAvailable(@BusId) → 1/0</summary>
        public static bool IsBusAvailable(int busId)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn,
                "SELECT dbo.fn_IsBusAvailable(@BusId)",
                ("@BusId", busId));
            return Convert.ToBoolean(cmd.ExecuteScalar() ?? false);
        }

        /// <summary>fn_GetDriverRevenue(@DriverId)</summary>
        public static double GetDriverRevenue(int driverId)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn,
                "SELECT dbo.fn_GetDriverRevenue(@DriverId)",
                ("@DriverId", driverId));
            return Convert.ToDouble(cmd.ExecuteScalar() ?? 0);
        }

        /// <summary>fn_GetBusUtilization(@BusId) → percentage</summary>
        public static double GetBusUtilization(int busId)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn,
                "SELECT dbo.fn_GetBusUtilization(@BusId)",
                ("@BusId", busId));
            return Convert.ToDouble(cmd.ExecuteScalar() ?? 0);
        }

        // ════════════════════════════════════════════════════════════════════
        // STORED PROCEDURES
        // ════════════════════════════════════════════════════════════════════

        /// <summary>sp_GetFullDashboard → DashboardStats</summary>
        public static DashboardStats GetFullDashboard()
        {
            using var conn = OpenConnection();
            using var cmd = BuildSP(conn, "sp_GetFullDashboard");
            using var r = cmd.ExecuteReader();
            var s = new DashboardStats();
            if (r.Read())
            {
                s.TotalBuses           = Read<int>(r, "TotalBuses");
                s.ActiveBuses          = Read<int>(r, "ActiveBuses");
                s.TotalDrivers         = Read<int>(r, "TotalDrivers");
                s.ActiveDrivers        = Read<int>(r, "ActiveDrivers");
                s.TotalRoutes          = Read<int>(r, "ActiveRoutes");
                s.TotalTripsToday      = Read<int>(r, "TripsToday");
                s.TotalRevenueToday    = Read<double>(r, "RevenueToday");
                s.TotalTripsThisMonth  = Read<int>(r, "TripsThisMonth");
                s.TotalRevenueThisMonth = Read<double>(r, "RevenueThisMonth");
            }
            return s;
        }

        /// <summary>sp_AddBus → returns new Bus Id</summary>
        public static int AddBus(string plate, string model, string brand, int year, int capacity, int officeId, string? notes)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSP(conn, "sp_AddBus",
                ("@PlateNumber", plate), ("@Model", model), ("@Brand", brand),
                ("@Year", year), ("@Capacity", capacity), ("@OfficeId", officeId), ("@Notes", notes));
            using var r = cmd.ExecuteReader();
            return r.Read() ? Read<int>(r, "NewBusId") : 0;
        }

        /// <summary>sp_AddDriver → returns new Driver Id</summary>
        public static int AddDriver(string fullName, string nationalId, string license,
            string phone, DateTime birthDate, int officeId, string? notes)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSP(conn, "sp_AddDriver",
                ("@FullName", fullName), ("@NationalId", nationalId),
                ("@LicenseNumber", license), ("@Phone", phone),
                ("@BirthDate", birthDate), ("@OfficeId", officeId), ("@Notes", notes));
            using var r = cmd.ExecuteReader();
            return r.Read() ? Read<int>(r, "NewDriverId") : 0;
        }

        /// <summary>sp_AssignDriverToBus</summary>
        public static void AssignDriverToBus(int driverId, int busId)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSP(conn, "sp_AssignDriverToBus",
                ("@DriverId", driverId), ("@BusId", busId));
            cmd.ExecuteNonQuery();
        }

        /// <summary>sp_AddTrip → returns new Trip Id</summary>
        public static int AddTrip(int routeId, int busId, int driverId, DateTime departure, int status = 0)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSP(conn, "sp_AddTrip",
                ("@RouteId", routeId), ("@BusId", busId), ("@DriverId", driverId),
                ("@DepartureTime", departure), ("@Status", status));
            using var r = cmd.ExecuteReader();
            return r.Read() ? Read<int>(r, "TripId") : 0;
        }

        /// <summary>sp_CompleteTrip</summary>
        public static void CompleteTrip(int tripId, DateTime arrival, int passengers, double revenue)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSP(conn, "sp_CompleteTrip",
                ("@TripId", tripId), ("@ArrivalTime", arrival),
                ("@PassengerCount", passengers), ("@Revenue", revenue));
            cmd.ExecuteNonQuery();
        }

        /// <summary>sp_SearchBuses</summary>
        public static List<Bus> SearchBuses(string? keyword = null, int? status = null, int? officeId = null)
        {
            var list = new List<Bus>();
            using var conn = OpenConnection();
            using var cmd = BuildSP(conn, "sp_SearchBuses",
                ("@Keyword", keyword), ("@Status", status), ("@OfficeId", officeId));
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Bus
                {
                    Id           = Read<int>(r, "Id"),
                    PlateNumber  = Read<string>(r, "PlateNumber") ?? "",
                    Brand        = Read<string>(r, "Brand") ?? "",
                    Model        = Read<string>(r, "Model") ?? "",
                    Year         = Read<int>(r, "Year"),
                    Capacity     = Read<int>(r, "Capacity"),
                    Status       = (BusStatus)Read<int>(r, "Status"),
                    TotalTrips   = Read<int>(r, "TotalTrips"),
                    TotalRevenue = Read<double>(r, "TotalRevenue"),
                    OfficeName   = Read<string>(r, "OfficeName") ?? "",
                    AssignedDriverName = Read<string>(r, "DriverName") ?? ""
                });
            return list;
        }

        /// <summary>sp_SearchDrivers</summary>
        public static List<Driver> SearchDrivers(string? keyword = null, int? status = null, int? officeId = null)
        {
            var list = new List<Driver>();
            using var conn = OpenConnection();
            using var cmd = BuildSP(conn, "sp_SearchDrivers",
                ("@Keyword", keyword), ("@Status", status), ("@OfficeId", officeId));
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Driver
                {
                    Id              = Read<int>(r, "Id"),
                    FullName        = Read<string>(r, "FullName") ?? "",
                    NationalId      = Read<string>(r, "NationalId") ?? "",
                    LicenseNumber   = Read<string>(r, "LicenseNumber") ?? "",
                    Phone           = Read<string>(r, "Phone") ?? "",
                    Status          = (DriverStatus)Read<int>(r, "Status"),
                    TotalTrips      = Read<int>(r, "TotalTrips"),
                    Rating          = Read<double>(r, "Rating"),
                    OfficeName      = Read<string>(r, "OfficeName") ?? "",
                    AssignedBusPlate = Read<string>(r, "AssignedBus") ?? ""
                });
            return list;
        }

        /// <summary>sp_IssueTicket → returns new Ticket Id and TicketNumber</summary>
        public static (int Id, string Number) IssueTicket(string passengerName, int routeId, int type, double price)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSP(conn, "sp_IssueTicket",
                ("@PassengerName", passengerName), ("@RouteId", routeId),
                ("@Type", type), ("@Price", price));
            using var r = cmd.ExecuteReader();
            if (r.Read())
                return (Read<int>(r, "NewTicketId"), Read<string>(r, "TicketNumber") ?? "");
            return (0, "");
        }

        /// <summary>sp_GetUnreadNotifications</summary>
        public static List<Notification> GetUnreadNotifications()
        {
            var list = new List<Notification>();
            using var conn = OpenConnection();
            using var cmd = BuildSP(conn, "sp_GetUnreadNotifications");
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Notification
                {
                    Id        = Read<int>(r, "Id"),
                    Title     = Read<string>(r, "Title") ?? "",
                    Message   = Read<string>(r, "Message") ?? "",
                    Type      = Read<string>(r, "Type") ?? "info",
                    CreatedAt = Read<DateTime>(r, "CreatedAt")
                });
            return list;
        }

        /// <summary>sp_MarkNotificationsRead</summary>
        public static int MarkNotificationsRead()
        {
            using var conn = OpenConnection();
            using var cmd = BuildSP(conn, "sp_MarkNotificationsRead");
            using var r = cmd.ExecuteReader();
            return r.Read() ? Read<int>(r, "UpdatedCount") : 0;
        }

        // ════════════════════════════════════════════════════════════════════
        // GENERIC CRUD (direct SQL for Update/Delete not covered by SPs)
        // ════════════════════════════════════════════════════════════════════

        public static void UpdateBus(Bus b)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn,
                @"UPDATE Buses SET PlateNumber=@p, Brand=@br, Model=@mo,
                  Capacity=@cap, Status=@st, Notes=@n WHERE Id=@id",
                ("@p", b.PlateNumber), ("@br", b.Brand), ("@mo", b.Model),
                ("@cap", b.Capacity), ("@st", (int)b.Status), ("@n", b.Notes), ("@id", b.Id));
            cmd.ExecuteNonQuery();
        }

        public static void DeleteBus(int id)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn, "DELETE FROM Buses WHERE Id=@id", ("@id", id));
            cmd.ExecuteNonQuery();
        }

        public static void UpdateDriver(Driver d)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn,
                @"UPDATE Drivers SET FullName=@fn, Phone=@ph, LicenseNumber=@ln,
                  Status=@st, Notes=@n WHERE Id=@id",
                ("@fn", d.FullName), ("@ph", d.Phone), ("@ln", d.LicenseNumber),
                ("@st", (int)d.Status), ("@n", d.Notes), ("@id", d.Id));
            cmd.ExecuteNonQuery();
        }

        public static void DeleteDriver(int id)
        {
            using var conn = OpenConnection();
            using var cmd = BuildSQL(conn, "DELETE FROM Drivers WHERE Id=@id", ("@id", id));
            cmd.ExecuteNonQuery();
        }

        public static bool TestConnection()
        {
            try
            {
                using var conn = OpenConnection();
                return conn.State == System.Data.ConnectionState.Open;
            }
            catch { return false; }
        }
    }
}
