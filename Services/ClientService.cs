using System;

namespace DependencyInjection.Services;

public class ClientService : IClientService
{
    public string GetClientInfo(int clientId)
    {
       return $"Client Info for Client ID: {clientId}";
    }
}
