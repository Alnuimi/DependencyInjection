using System;

namespace DependencyInjection.Services;

public class DependencyServiceV1 : IDependencyService
{
    public string DoSomething()
    {
        return "DependencyServiceV is doing something V1!";
    }
}
