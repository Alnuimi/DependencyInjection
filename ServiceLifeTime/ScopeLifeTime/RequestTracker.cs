using System;

namespace DependencyInjection.ServiceLifeTime.ScopeLifeTime;

public class RequestTracker
{
     public string RequestId { get; } = Guid.NewGuid().ToString()[..10];
}
