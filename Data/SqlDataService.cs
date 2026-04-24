using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using TransportManagement.Models;

namespace TransportManagement.Data
{
    public class SqlDataService
    {
        // Replace with your actual SQL Server connection string
        private readonly string _connectionString = "Server=localhost;Database=TransportDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private static SqlDataService? _instance;
        public static SqlDataService Instance => _instance ??= new SqlDataService();

        private SqlDataService() { }

        // ==========================================
        // Using Stored Procedure: sp_GetDashboardStats
        // ==========================================
        public DashboardStats GetDashboardStatsFromDB()
        {
            var stats = new DashboardStats();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("sp_GetDashboardStats", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            stats.TotalBuses = Convert.ToInt32(reader["TotalBuses"]);
                            stats.ActiveBuses = Convert.ToInt32(reader["ActiveBuses"]);
                            stats.TotalDrivers = Convert.ToInt32(reader["TotalDrivers"]);
                            stats.ActiveDrivers = Convert.ToInt32(reader["ActiveDrivers"]);
                            stats.TotalTripsToday = Convert.ToInt32(reader["TotalTripsToday"]);
                            stats.TotalTripsThisMonth = Convert.ToInt32(reader["TotalTripsMonth"]);
                            stats.TotalRevenueToday = Convert.ToDouble(reader["TotalRevenueToday"]);
                            stats.TotalRevenueThisMonth = Convert.ToDouble(reader["TotalRevenueMonth"]);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception
                Console.WriteLine(ex.Message);
            }

            return stats;
        }

        // ==========================================
        // Using View: vw_ActiveBuses
        // ==========================================
        public List<Bus> GetActiveBuses()
        {
            var activeBuses = new List<Bus>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("SELECT * FROM vw_ActiveBuses", conn))
                {
                    cmd.CommandType = CommandType.Text;
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            activeBuses.Add(new Bus
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                PlateNumber = reader["PlateNumber"].ToString() ?? "",
                                Brand = reader["Brand"].ToString() ?? "",
                                Model = reader["Model"].ToString() ?? "",
                                Capacity = Convert.ToInt32(reader["Capacity"]),
                                OfficeName = reader["OfficeName"].ToString() ?? "",
                                AssignedDriverName = reader["DriverName"].ToString() ?? "",
                                Status = BusStatus.Active
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return activeBuses;
        }

        // ==========================================
        // Using Function: fn_GetTotalRevenueByRoute
        // ==========================================
        public double GetTotalRevenueByRoute(int routeId)
        {
            double totalRevenue = 0;

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("SELECT dbo.fn_GetTotalRevenueByRoute(@RouteId)", conn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@RouteId", routeId);

                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        totalRevenue = Convert.ToDouble(result);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return totalRevenue;
        }

        // ==========================================
        // Using Stored Procedure: sp_AddTrip (which fires Triggers)
        // ==========================================
        public int AddTrip(Trip newTrip)
        {
            int newTripId = 0;

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("sp_AddTrip", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    
                    cmd.Parameters.AddWithValue("@RouteId", newTrip.RouteId);
                    cmd.Parameters.AddWithValue("@BusId", newTrip.BusId);
                    cmd.Parameters.AddWithValue("@DriverId", newTrip.DriverId);
                    cmd.Parameters.AddWithValue("@DepartureTime", newTrip.DepartureTime);
                    cmd.Parameters.AddWithValue("@Status", (int)newTrip.Status);

                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        newTripId = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return newTripId;
        }
    }
}
