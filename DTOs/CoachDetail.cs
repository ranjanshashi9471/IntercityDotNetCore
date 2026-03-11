using TrainBooking.Api;

public class CoachDetail
{
    public required string CoachNumber { get; set; }

    public string? ClassType { get; set; }

    public int TotalSeats { get; set; }

    public DateTime? DateFrom { get; set; }

    public DateTime? DateTo { get; set; }

    public bool? IsActive { get; set; }

}