using Restaurants.Application.Extention;
using Restaurants.Domain.Entities;
using Restaurants.Infrastructure;
using Restaurants.Infrastructure.Seeders;
using Restaurants_Using_Clean_Architecture.Middlewares;
using Serilog;
using Serilog.Events;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
 
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<ErrorHandlingMiddlewares>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddAuthentication();
builder.Services.AddApplication(); 
builder.Services.AddInfrastructure(builder.Configuration);


builder.Host.UseSerilog((context, configuration) =>
configuration.ReadFrom.Configuration(context.Configuration) 

);

var app = builder.Build();

var scope = app.Services.CreateScope();
var seeder = scope.ServiceProvider.GetRequiredService<IRestaurantSeeder>();
await seeder.Seed();

app.UseMiddleware<ErrorHandlingMiddlewares>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.MapGroup("api/identity")
    .WithTags("identity")
    .MapIdentityApi<ApplicationUser>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
