using System;

namespace DependencyInjection.Services;

public class PayPalService : IPaymentProvider
{
    public string Pay(decimal amount)
    {
        return $"Paid {amount} using PayPal.";
    }
}
