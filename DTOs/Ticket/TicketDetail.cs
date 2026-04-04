using TrainBooking.Api.DTOs.Passenger;

namespace TrainBooking.Api.DTOs.Ticket;

public class TicketDetails
{
    public string PNRNumber { get; set; }

    public int UserId { get; set; }

    public int TrainNo { get; set; }

    public string JourneyDate { get; set; }

    public string SourceStationCode { get; set; }

    public string DestinationStationCode { get; set; }

    public List<PassengerDetail> PassengerDetails { get; set; }
}