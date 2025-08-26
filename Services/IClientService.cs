using System;

namespace DependencyInjection.Services;

public interface IClientService
{
    string GetClientInfo(int clientId);
}
