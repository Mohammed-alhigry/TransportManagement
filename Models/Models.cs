using System;
using System.Collections.Generic;

namespace TransportManagement.Models
{
    public enum UserRole { Admin, User }
    public enum BusStatus { Active, Maintenance, OutOfService }
    public enum DriverStatus { Active, OnLeave, Inactive }
    public enum TripStatus { Scheduled, InProgress, Completed, Cancelled }
    public enum TicketType { Single, Monthly, Weekly, Student, Senior }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Email { get; set; } = "";
        public string FullName { get; set; } = "";
        public UserRole Role { get; set; } = UserRole.User;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class Bus
    {
        public int Id { get; set; }
        public string PlateNumber { get; set; } = "";
        public string Model { get; set; } = "";
        public string Brand { get; set; } = "";
        public int Year { get; set; }
        public int Capacity { get; set; }
        public BusStatus Status { get; set; } = BusStatus.Active;
        public int? AssignedDriverId { get; set; }
        public string AssignedDriverName { get; set; } = "";
        public DateTime LastMaintenanceDate { get; set; }
        public int OfficeId { get; set; }
        public string OfficeName { get; set; } = "";
        public string Notes { get; set; } = "";
        public int TotalTrips { get; set; }
        public double TotalRevenue { get; set; }
    }

    public class Driver
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string NationalId { get; set; } = "";
        public string LicenseNumber { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime BirthDate { get; set; }
        public DateTime HireDate { get; set; } = DateTime.Now;
        public DriverStatus Status { get; set; } = DriverStatus.Active;
        public int? AssignedBusId { get; set; }
        public string AssignedBusPlate { get; set; } = "";
        public int OfficeId { get; set; }
        public string OfficeName { get; set; } = "";
        public int TotalTrips { get; set; }
        public double Rating { get; set; } = 5.0;
        public string Notes { get; set; } = "";
    }

    public class Route
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public string StartStation { get; set; } = "";
        public string EndStation { get; set; } = "";
        public double Distance { get; set; }
        public int EstimatedDuration { get; set; }
        public double BasePrice { get; set; }
        public bool IsActive { get; set; } = true;
        public List<Station> Stations { get; set; } = new();
        public int TotalTrips { get; set; }
        public double TotalRevenue { get; set; }
    }

    public class Station
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public int RouteId { get; set; }
        public int OrderInRoute { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class Schedule
    {
        public int Id { get; set; }
        public int RouteId { get; set; }
        public string RouteName { get; set; } = "";
        public int BusId { get; set; }
        public string BusPlate { get; set; } = "";
        public int DriverId { get; set; }
        public string DriverName { get; set; } = "";
        public TimeSpan DepartureTime { get; set; }
        public TimeSpan ArrivalTime { get; set; }
        public string OperatingDays { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public DateTime ValidFrom { get; set; }
        public DateTime ValidTo { get; set; }
    }

    public class Trip
    {
        public int Id { get; set; }
        public int RouteId { get; set; }
        public string RouteName { get; set; } = "";
        public int BusId { get; set; }
        public string BusPlate { get; set; } = "";
        public int DriverId { get; set; }
        public string DriverName { get; set; } = "";
        public DateTime DepartureTime { get; set; }
        public DateTime? ArrivalTime { get; set; }
        public TripStatus Status { get; set; } = TripStatus.Scheduled;
        public int PassengerCount { get; set; }
        public double Revenue { get; set; }
        public string Notes { get; set; } = "";
    }

    public class Ticket
    {
        public int Id { get; set; }
        public string TicketNumber { get; set; } = "";
        public TicketType Type { get; set; }
        public int RouteId { get; set; }
        public string RouteName { get; set; } = "";
        public double Price { get; set; }
        public DateTime IssuedAt { get; set; } = DateTime.Now;
        public DateTime? ValidUntil { get; set; }
        public string PassengerName { get; set; } = "";
        public bool IsUsed { get; set; } = false;
    }

    public class Office
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Manager { get; set; } = "";
        public bool IsActive { get; set; } = true;
        public int BusCount { get; set; }
        public int DriverCount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class Notification
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Message { get; set; } = "";
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string Type { get; set; } = "info";
    }

    public class DashboardStats
    {
        public int TotalBuses { get; set; }
        public int ActiveBuses { get; set; }
        public int TotalDrivers { get; set; }
        public int ActiveDrivers { get; set; }
        public int TotalRoutes { get; set; }
        public int TotalTripsToday { get; set; }
        public int TotalTripsThisMonth { get; set; }
        public double TotalRevenueToday { get; set; }
        public double TotalRevenueThisMonth { get; set; }
        public int TotalPassengersToday { get; set; }
        public List<(string Month, double Revenue)> MonthlyRevenue { get; set; } = new();
        public List<(string Route, int Trips)> TopRoutes { get; set; } = new();
        public List<(string Status, int Count)> BusStatusDistribution { get; set; } = new();
    }
}
