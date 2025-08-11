using AppCore.Interfaces;
using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services
{
    public class StripeService : IStripeService
    {
        private readonly IConfiguration _config;
     
        public StripeService(IConfiguration config)
        {
            _config = config;
            StripeConfiguration.ApiKey = _config["Stripe:SecretKey"];
          
            
         
        }

        public async Task<string> CreateCheckoutSessionAsync(Guid userId, string planType)
        {
            // Map your internal plan to Stripe price ID
            var priceId = GetStripePriceId(planType);

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                Mode = "subscription",
                LineItems = new List<SessionLineItemOptions>    
            {
                new SessionLineItemOptions
                {
                    Price = priceId,
                    Quantity = 1
                }
            },
                Metadata = new Dictionary<string, string>
            {
                { "userId", userId.ToString() },
                { "planType", planType }
            },
                SuccessUrl = _config["Stripe:SuccessUrl"],
                CancelUrl = _config["Stripe:CancelUrl"]
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);
            return session.Url;
        }

        private string GetStripePriceId(string planType)
        {
            return planType switch
            {
                "basic_3_months" => "price_1RqVhO04VOO4XGrMGIwJBFbf",
                "standard_6_months" => "price_def456",
                "premium_1_year" => "price_xyz789",
                _ => throw new ArgumentException("Invalid plan type")
            };
        }
    }
}