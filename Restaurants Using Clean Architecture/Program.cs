using Restaurants.Application.Extention;
using Restaurants.Infrastructure;
using Restaurants.Infrastructure.Seeders;
using Serilog;
using Serilog.Events;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddApplication(); 
builder.Services.AddInfrastructure(builder.Configuration);


builder.Host.UseSerilog((context, configuration) =>
configuration.MinimumLevel.Override("Microsoft",LogEventLevel.Warning)  
.MinimumLevel.Override("Microsoft.EntityFrameworkCore",LogEventLevel.Information)  
.WriteTo.Console());

var app = builder.Build();

var scope = app.Services.CreateScope();
var seeder = scope.ServiceProvider.GetRequiredService<IRestaurantSeeder>();
await seeder.Seed();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
