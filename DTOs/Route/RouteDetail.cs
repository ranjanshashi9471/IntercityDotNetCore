namespace TrainBooking.Api.DTOs.Route;

public class RouteDetail
{
    public string RouteNo { get; set; }

    public string RouteName { get; set; }

    public string StartStationCode { get; set; }

    public string EndStationCode { get; set; }

    public decimal TotalDistance { get; set; }
}