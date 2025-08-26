using System;

namespace DependencyInjection.Services;

public interface IPaymentProvider
{
    string Pay(decimal amount);
}
