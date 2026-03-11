using System.Numerics;

public class ExportTrainDetails
{
    public int TrainNo { get; set; }

    public required string TrainName { get; set; }

    public int? TotalDistance { get; set; }

    public required string StartStation { get; set; }

    public required string EndStation { get; set; }

    public DateTime? ArrivalTime { get; set; }

    public DateTime? DepartureTime { get; set; }

    public TimeSpan JourneyTime { get; set; }

    public string? RouteNo { get; set; }
}

public class ImportTrainDetails
{
    public int TrainNo { get; set; }

    public required string TrainName { get; set; }

    public required string RouteNo { get; set; }

    public required TimeSpan JourneyTime { get; set; }
}