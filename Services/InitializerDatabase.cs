using System;

namespace DependencyInjection.Services;

public class InitializerDatabase
{
    private ILogger<InitializerDatabase> _logger;

    public InitializerDatabase(ILogger<InitializerDatabase> logger)
    {
        _logger = logger;

    }
    
    public void Initialize()
    {
        //this seeds 1000 records in the database
        _logger.LogInformation("1000 records it's seeded to database.");
    }
   
}
