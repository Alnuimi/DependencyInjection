using DependencyInjection;
using DependencyInjection.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddWeatherServices();

var app = builder.Build();

app.MapGet("/weather/city/{city}",
(string city, [FromServices] IWeatherService weatherService, ILogger<Program> logger) =>
{
    logger.LogInformation("Received request for weather in city: {City}", city);
    var result = weatherService.GetCurrentWeather(city);
    logger.LogInformation("Finished Processed request for weather in city: {City}", city);
    return Results.Ok(result);

});


app.MapGet("/dependency/single",
([FromServices] IDependencyService dependencyService) =>
{
    var result = dependencyService.DoSomething();
    return Results.Ok(result);
});


app.MapGet("/dependency/multiple",
(IEnumerable<IDependencyService> dependencyServices) =>
{
    var result = string.Empty;
    foreach (var service in dependencyServices)
    {
        result += service.DoSomething();
    }

    return Results.Ok(result);
});

app.MapGet("/dependency-count",
(IServiceProvider sp) =>
{
    var services = sp.GetServices<IDependencyService>();
    return Results.Ok(services.Count());
});


app.MapGet("/payment/pay/{amount}",(decimal  amount,IPaymentProvider  paymentProvider) =>
{
    var result = paymentProvider.Pay(amount);
    return Results.Ok(result);
});


///<summary>
/// Service Lifetimes
///</summary>


// Singleton: A single instance is created and shared throughout the application's lifetime.
app.MapGet("/lifetime/singleton",
([FromServices] DependencyInjection.ServiceLifeTime.SingletonLifeTime.ServiceA serviceA,
 [FromServices] DependencyInjection.ServiceLifeTime.SingletonLifeTime.ServiceB serviceB
 ) =>
{

    return Results.Ok(new
    { 
        RequestA = serviceA.GetInfo(),
        RequestB = serviceB.GetInfo()
    });
});

// Scoped: A new instance is created per scope (e.g., per web request).
app.MapGet("/lifetime/scope",
([FromServices] DependencyInjection.ServiceLifeTime.ScopeLifeTime.ServiceA serviceA,
 [FromServices] DependencyInjection.ServiceLifeTime.ScopeLifeTime.ServiceB serviceB
 ) =>
{

    return Results.Ok(new
    {
        RequestA = serviceA.GetInfo(),
        RequestB = serviceB.GetInfo()
    });
});

// Transient: A new instance is created each time it is requested.
app.MapGet("/lifetime/transient",
([FromServices] DependencyInjection.ServiceLifeTime.TransientLifeTime.ServiceA serviceA,
 [FromServices] DependencyInjection.ServiceLifeTime.TransientLifeTime.ServiceB serviceB
 ) =>
{

    return Results.Ok(new
    {
        RequestA = serviceA.GetInfo(),
        RequestB = serviceB.GetInfo()
    });
});

// using the scoped service to initialize the database

using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<InitializerDatabase>();
    initializer.Initialize();
}
app.Run();
