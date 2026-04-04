namespace TrainBooking.Api.DTOs.Train;

public class SearchTrainInput
{
    public string? FromStation { get; set; }

    public string? ToStation { get; set; }

    public DateTime? TravelDate { get; set; }

    public IntercityConstants.ClassTypeConstants ClassType { get; set; }
}