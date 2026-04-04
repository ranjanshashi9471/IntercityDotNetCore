namespace TrainBooking.Api.DTOs.Coach;

public class CoachDetail
{
    public required string CoachNumber { get; set; }

    public required string ClassType { get; set; }

    public int TotalSeats { get; set; }

    public DateTime? DateFrom { get; set; }

    public DateTime? DateTo { get; set; }

    public bool? IsActive { get; set; }

}