using System;

namespace DependencyInjection.ServiceLifeTime.ScopeLifeTime;

public class ServiceA
{
    private readonly string _requestId;
    public ServiceA(RequestTracker requestTracker)
    {
        _requestId = requestTracker.RequestId;
    }

    public string GetInfo()
    {
        return $"ServiceA with scope lifetime: RequestId {_requestId}";
    }
}
