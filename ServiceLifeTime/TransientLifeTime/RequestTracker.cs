using System;

namespace DependencyInjection.ServiceLifeTime.TransientLifeTime;

public class RequestTracker
{
     public string RequestId { get; } = Guid.NewGuid().ToString()[..10];
}
