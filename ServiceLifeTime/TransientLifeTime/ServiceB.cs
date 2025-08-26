using System;

namespace DependencyInjection.ServiceLifeTime.TransientLifeTime;

public class ServiceB
{
     private readonly string _requestId;
    public ServiceB(RequestTracker requestTracker)
    {
        _requestId = requestTracker.RequestId;
    }

    public string GetInfo()
    {
        return $"ServiceB with transient lifetime: RequestId {_requestId}";
    }
}
