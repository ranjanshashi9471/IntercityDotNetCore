using TrainBooking.Api.Abstractions;

public class InfoEndpoints : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/info")
                       .WithTags("Info");

        // GET: api/info
        // group.MapGet("/", GetInfo);
    }
}