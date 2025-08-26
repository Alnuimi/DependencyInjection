using System;

namespace DependencyInjection.ServiceLifeTime.SingletonLifeTime;

public class ServiceB
{
    private readonly string _requestId;
    public ServiceB(RequestTracker requestTracker)
    {
        _requestId = requestTracker.RequestId;
    }

    public string GetInfo()
    {
        return $"ServiceB with singleton lifetime: RequestId {_requestId}";
    }
}
