using System;

namespace DependencyInjection.ServiceLifeTime.TransientLifeTime;

public class ServiceA
{
    private readonly string _requestId;
    public ServiceA(RequestTracker requestTracker)
    {
        _requestId = requestTracker.RequestId;
    }

    public string GetInfo()
    {
        return $"ServiceA with transient lifetime: RequestId {_requestId}";
    }
}
