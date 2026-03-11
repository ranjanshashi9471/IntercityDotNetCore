using TrainBooking.Api.Abstractions;

namespace TrainBooking.Api.Endpoints;

public class CoachEndpoints : IEndpoint
{

    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/coach")
                       .WithTags("Coach");

        // GET: api/coach
        group.MapGet("/", GetAllCoaches);

        // GET: api/coach/active
        group.MapGet("/active", GetActiveCoaches);

        // POST: api/coach
        group.MapPost("/", AddCoach);

        // PUT: api/coach
        group.MapPut("/", UpdateCoach);

        // DELETE: api/coach
        group.MapDelete("/", DeleteCoach);
    }

    private async Task<IResult> GetAllCoaches(
        ICoachService coachService)
    {
        var coaches = await coachService.GetAllCoachesAsync();
        return Results.Ok(coaches);
    }

    private async Task<IResult> GetActiveCoaches(
        ICoachService coachService)
    {
        var coaches = await coachService.GetAllActiveCoachesAsync();
        return Results.Ok(coaches);
    }

    private async Task<IResult> AddCoach(
        CoachDetail coachDetail,
        ICoachService coachService)
    {
        await coachService.AddCoach(coachDetail);

        return Results.Created(
            "/api/coach",
            "Coach Added Successfully");
    }

    private async Task<IResult> UpdateCoach(
        CoachDetail coachDetail,
        ICoachService coachService)
    {
        await coachService.UpdateCoach(coachDetail);

        return Results.Accepted(
            "/api/coach",
            "Coach Updated Successfully");
    }

    private async Task<IResult> DeleteCoach(
        CoachDetail coachDetail,
        ICoachService coachService)
    {
        await coachService.DeleteCoach(coachDetail);

        return Results.Accepted(
            "/api/coach",
            "Coach Deleted Successfully");
    }

}