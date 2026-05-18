using System.Collections.Generic;  // ← ADD THIS LINE

public class Vehicle
{
    public int Id { get; set; }
    public int CustomerId { get; set; }

    public string Make { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }
    public string LicensePlate { get; set; } = string.Empty;

    public string? VIN { get; set; }

    public Customer? Customer { get; set; }

    // This requires System.Collections.Generic
    public List<ServiceHistory> ServiceHistories { get; set; } = new();

    public string VehicleNumber => LicensePlate;
}