namespace Fleet.Application.DTOs.Dashboard;

public class FleetDashboardDto
{
    public int TotalVehicles { get; set; }

    public int AvailableVehicles { get; set; }

    public int VehiclesInTransport { get; set; }

    public int VehiclesInMaintenance { get; set; }

    public int InactiveVehicles { get; set; }

    public int TotalTrucks { get; set; }

    public int TotalTrailers { get; set; }

    public int TotalDocuments { get; set; }

    public int ExpiredDocuments { get; set; }

    public int ExpiringWithin7Days { get; set; }

    public int ExpiringWithin15Days { get; set; }

    public int ExpiringWithin30Days { get; set; }
}