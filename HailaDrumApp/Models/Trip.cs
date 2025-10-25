using System;
using System.Collections.Generic;

namespace HailaDrumApp.Models;

public partial class Trip
{
    public int Id { get; set; }

    public string StartLocation { get; set; } = null!;

    public string EndLocation { get; set; } = null!;

    public double DistanceKm { get; set; }

    public double DurationHours { get; set; }

    public double FuelUsedL { get; set; }

    public double TotalCostLei { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Stops { get; set; } = null!;
}
