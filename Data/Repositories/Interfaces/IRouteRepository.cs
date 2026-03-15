using TrainBooking.Api.DTOs.Route;

namespace TrainBooking.Api.Data.Repositories.Interfaces;

public interface IRouteRepository
{
    Task<List<RouteDetail>> GetRoutesByTrainNumber(string trainNumber);

    Task AddRoute(RouteDetail routeDetails);

    Task UpdateRoute(RouteDetail routeDetails);

    Task DeleteRoute(int routeId);

    Task<List<RouteDetail>> GetAllRoutes();
}