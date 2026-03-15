namespace TrainBooking.Api.DTOs.Train;

public class ImportTrainDetails
{
    public int TrainNo { get; set; }

    public required string TrainName { get; set; }

    public required string RouteNo { get; set; }

    public required TimeSpan JourneyTime { get; set; }
}