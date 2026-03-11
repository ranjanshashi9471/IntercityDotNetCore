public interface IRouteRepository
{
    Task<List<RouteDetail>> GetRoutesByTrainNumber(string trainNumber);

    Task AddRoute(RouteDetail routeDetails);

    Task UpdateRoute(RouteDetail routeDetails);

    Task DeleteRoute(int routeId);

    Task<List<RouteDetail>> GetAllRoutes();
}