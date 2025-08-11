using Domain.Entity;
using Stripe.Checkout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AppCore.Interfaces
{
    public interface ISubscriptionService
    {
        Task ProcessCheckoutCompletedAsync(Session session);
        Task ProcessInvoicePaidAsync(Stripe.Invoice invoice);
        Task ProcessSubscriptionCancelledAsync(Stripe.Subscription subscription);
    }

}
