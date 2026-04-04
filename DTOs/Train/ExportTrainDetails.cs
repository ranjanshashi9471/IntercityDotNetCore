namespace TrainBooking.Api.DTOs.Train;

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