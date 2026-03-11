using TrainBooking.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();

// Configure middleware
app.UseApplicationMiddleware();

app.Run();