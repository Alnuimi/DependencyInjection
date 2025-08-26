using System;

namespace DependencyInjection.Services;

public class DependencyServiceV2 : IDependencyService
{
    public string DoSomething()
    {
        return "DependencyServiceV is doing something V2!";
    }
}
