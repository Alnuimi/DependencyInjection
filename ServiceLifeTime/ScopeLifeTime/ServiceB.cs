using System;

namespace DependencyInjection.ServiceLifeTime.ScopeLifeTime;

public class ServiceB
{
    private readonly string _requestId;
    public ServiceB(RequestTracker requestTracker)
    {
        _requestId = requestTracker.RequestId;
    }

    public string GetInfo()
    {
        return $"ServiceB with scope lifetime: RequestId {_requestId}";
    }
}
