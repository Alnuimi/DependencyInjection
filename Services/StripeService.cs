using System;

namespace DependencyInjection.Services;

public class StripeService : IPaymentProvider
{
    public string Pay(decimal amount)
    {
       return $"Paid {amount} using Stripe.";
    }
}
