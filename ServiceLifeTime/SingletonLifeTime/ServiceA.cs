using System;

namespace DependencyInjection.ServiceLifeTime.SingletonLifeTime;

public class ServiceA
{
    private readonly string _requestId;
    public ServiceA(RequestTracker requestTracker)
    {
        _requestId = requestTracker.RequestId;
    }

    public string GetInfo()
    {
        return $"ServiceA with singleton lifetime: RequestId {_requestId}";
    }
}
