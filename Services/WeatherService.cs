using System;

namespace DependencyInjection.Services;

public class WeatherService : IWeatherService
{
    private IClientService _clientService;
    public WeatherService(IClientService clientService)
    {
        _clientService = clientService;
    }
    public string GetCurrentWeather(string location)
    {
        // In a real implementation, this method would call a weather API.
        var clientInfo = _clientService.GetClientInfo(123); // Example usage of ClientService
        return $"The current weather in {location} is Sunny, 25°C. {clientInfo}";
    }
}
