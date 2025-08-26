using System;
using DependencyInjection.Services;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddWeatherServices(this IServiceCollection services)
    {
        services.AddTransient<IClientService, ClientService>();
        services.AddTransient<IWeatherService, WeatherService>();

        //Multiple Implementations of the same interface, Multiple registrations on IoC container with same interface on tow different services 
        services.AddTransient<IDependencyService, DependencyServiceV1>();
        services.TryAddTransient<IDependencyService, DependencyServiceV2>();
        services.TryAddTransient<IDependencyService, DependencyServiceV2>();


        // Factory pattern for selecting payment provider based on configuration
        services.AddTransient<IPaymentProvider>(sp =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            var providerType = config.GetValue<string>("PaymentProvider") ?? "PayPal";

            return providerType switch
            {
                "PayPal" => new PayPalService(),
                "Stripe" => new StripeService(),
                _ => throw new InvalidOperationException("Unsupported payment provider")
            };

        });
        // using reversed dependencies at startup application
        services.AddSingleton<InitializerDatabase>();

        /// <summary>
        /// Service Lifetimes
        /// </summary>
        /// Singleton: A single instance is created and shared throughout the application's lifetime.
        
        services.AddTransient<ServiceLifeTime.SingletonLifeTime.ServiceA>();
        services.AddTransient<ServiceLifeTime.SingletonLifeTime.ServiceB>();
        services.AddSingleton<ServiceLifeTime.SingletonLifeTime.RequestTracker>();

        /// <summary>
        /// Service Lifetimes
        /// </summary>
        /// Scoped: A new instance is created per scope (e.g., per web request).
        services.AddTransient<ServiceLifeTime.ScopeLifeTime.ServiceA>();
        services.AddTransient<ServiceLifeTime.ScopeLifeTime.ServiceB>();
        services.AddScoped<ServiceLifeTime.ScopeLifeTime.RequestTracker>();

        /// <summary>
        /// Service Lifetimes
        /// </summary>
        /// Transient: A new instance is created each time it is requested.
        services.AddTransient<ServiceLifeTime.TransientLifeTime.ServiceA>();
        services.AddTransient<ServiceLifeTime.TransientLifeTime.ServiceB>();
        services.AddTransient<ServiceLifeTime.TransientLifeTime.RequestTracker>();

        return services;
    }
}
