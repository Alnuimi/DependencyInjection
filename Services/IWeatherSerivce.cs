using System;

namespace DependencyInjection.Services;

public interface IWeatherService
{
    string GetCurrentWeather(string location);
}
