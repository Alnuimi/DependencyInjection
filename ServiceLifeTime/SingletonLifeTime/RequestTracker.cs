using System;

namespace DependencyInjection.ServiceLifeTime.SingletonLifeTime;

public class RequestTracker
{
    public string RequestId { get; } = Guid.NewGuid().ToString()[..10];
}
