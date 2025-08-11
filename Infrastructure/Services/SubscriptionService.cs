using AppCore.Interfaces;
using Domain.Entity;
using Infrastructure.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json.Linq;
using Stripe;
using Stripe.Checkout;
using System;
using System.Threading.Tasks;
using DomainSubscription = Domain.Entity.Subscription;

namespace Infrastructure.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly AppDbContext _db;
 

        public SubscriptionService(AppDbContext db)
        {
            _db = db;
           
        }

        public async Task ProcessCheckoutCompletedAsync(Session session)
        {
            Console.WriteLine("ProcessCheckoutCompletedAsync called");

            try
            {
                Console.WriteLine("Session ID: " + session.Id);
                Console.WriteLine("Session metadata:");
                foreach (var kvp in session.Metadata)
                {
                    Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
                }

                if (!session.Metadata.ContainsKey("userId") || !session.Metadata.ContainsKey("planType"))
                {
                    Console.WriteLine("Missing metadata keys (userId or planType)");
                    return;
                }

                var userId = Guid.Parse(session.Metadata["userId"]);
                var planType = session.Metadata["planType"];
                var stripeSubscriptionId = session.SubscriptionId!;
                var stripeCustomerId = session.CustomerId!;

                Console.WriteLine($"Parsed userId: {userId}");
                Console.WriteLine($"Plan type: {planType}");
                Console.WriteLine($"Stripe Subscription ID: {stripeSubscriptionId}");
                Console.WriteLine($"Stripe Customer ID: {stripeCustomerId}");

                var stripeApi = new global::Stripe.SubscriptionService();
                global::Stripe.Subscription stripeSubscription = await stripeApi.GetAsync(stripeSubscriptionId);

                Console.WriteLine("Fetched Stripe Subscription:");
                Console.WriteLine($"  Status: {stripeSubscription.Status}");
              

                var entity = new DomainSubscription
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    PlanType = planType,
                    Status = stripeSubscription.Status ?? "incomplete",
                    StripeSubscriptionId = stripeSubscriptionId,
                    CurrentPeriodStart = stripeSubscription.Items.Data.Max(x => x.CurrentPeriodStart),
                    CurrentPeriodEnd = stripeSubscription.Items.Data.Max(x => x.CurrentPeriodEnd),
                    CancelAt = stripeSubscription.CancelAt,
                    CanceledAt = stripeSubscription.CanceledAt,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _db.Set<DomainSubscription>().Add(entity);
                Console.WriteLine("Subscription entity added to DB context");

                await _db.SaveChangesAsync();
                Console.WriteLine("Database changes saved successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR in ProcessCheckoutCompletedAsync:");
                Console.WriteLine(ex.ToString());
            }
        }







        //public async Task ProcessInvoicePaidAsync(Stripe.Invoice invoice,Session session)
        //{
        //    try
        //    {
        //        Console.WriteLine("🔔 Entered ProcessInvoicePaidAsync");
        //        Console.WriteLine($"📄 Invoice ID: {invoice?.Id}");

        //        var stripeSubscriptionId = invoice.Lines?
        //                                             .Data?
        //                                             .FirstOrDefault(li =>
        //                                             {
        //                                                 var details = li.Parent?.SubscriptionItemDetails;
        //                                                 return details != null && !string.IsNullOrEmpty(details.Subscription);
        //                                             })
        //                                             ?.Parent
        //                                             .SubscriptionItemDetails
        //                                             .Subscription;

        //        // Get the subscription from Stripe
        //        var stripeService = new Stripe.SubscriptionService();
        //        var stripeSubscription = await stripeService.GetAsync(stripeSubscriptionId);

        //        var userId = Guid.Parse(session.Metadata["userId"]);
        //        var planType = session.Metadata["planType"];


        //        Console.WriteLine($"✅ Subscription metadata: userId={userId}, planType={planType}");

        //        if (string.IsNullOrEmpty(stripeSubscriptionId))
        //        {
        //            Console.WriteLine("🚫 Could not find subscription ID in invoice line. Exiting.");
        //            return;
        //        }

        //        Console.WriteLine($"🔗 Stripe Subscription ID: {stripeSubscriptionId}");


        //        if (string.IsNullOrWhiteSpace(planType))
        //        {
        //            Console.WriteLine("❌ PlanType is missing in metadata.");
        //            return;
        //        }



        //        // var subscription = await UpsertSubscriptionAsync(stripeSubscriptionId);
        //        var subscription = await UpsertSubscriptionAsync(stripeSubscriptionId, userId, planType);

        //        Console.WriteLine($" subscription is: {subscription}");
        //        Console.WriteLine($"👤 UserId: {subscription.UserId}, 🏷 PlanType: {subscription.PlanType}");

        //        subscription.Status = "active";
        //        subscription.CurrentPeriodEnd = DateTime.UtcNow
        //            .AddMonths(PlanHelper.GetMonthsFromPlan(subscription.PlanType));
        //        subscription.UpdatedAt = DateTime.UtcNow;

        //        Console.WriteLine($"🧪 Subscription PlanType: '{subscription.PlanType}'");


        //        await _db.SaveChangesAsync();
        //        Console.WriteLine("💾 Subscription updated successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("❌ Exception in ProcessInvoicePaidAsync");
        //        Console.WriteLine($"   Message: {ex.Message}");
        //        Console.WriteLine($"   StackTrace: {ex.StackTrace}");
        //    }
        //}

        public async Task ProcessInvoicePaidAsync(Stripe.Invoice invoice)
        {
            Console.WriteLine("🔔 Entered ProcessInvoicePaidAsync");
            Console.WriteLine($"📄 Invoice ID: {invoice.Id}");

            // 1) Get the Stripe subscription ID
            //var stripeSubscriptionId = invoice.SubscriptionId;

            var stripeSubscriptionId = invoice.Lines?
                                                 .Data?
                                                 .FirstOrDefault(li =>
                                                 {
                                                     var details = li.Parent?.SubscriptionItemDetails;
                                                     return details != null && !string.IsNullOrEmpty(details.Subscription);
                                                 })
                                                 ?.Parent
                                                 .SubscriptionItemDetails
                                                 .Subscription;
            if (string.IsNullOrEmpty(stripeSubscriptionId))
            {
                Console.WriteLine("🚫 No subscription ID on invoice. Exiting.");
                return;
            }

            Console.WriteLine($"🔗 Stripe Subscription ID: {stripeSubscriptionId}");

            // 2) Upsert (will create if missing, using Stripe API & metadata)
            var subscription = await UpsertSubscriptionAsync(stripeSubscriptionId);

            // 3) Update billing period
            subscription.Status = "active";
            subscription.CurrentPeriodEnd = DateTime.UtcNow
                .AddMonths(PlanHelper.GetMonthsFromPlan(subscription.PlanType));
            subscription.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            Console.WriteLine("💾 Subscription updated successfully.");
        }


        public async Task ProcessSubscriptionCancelledAsync(Stripe.Subscription stripeSub)
        {
            var sub = await _db.Subscriptions
                .FirstOrDefaultAsync(s => s.StripeSubscriptionId == stripeSub.Id);

            if (sub != null)
            {
                sub.Status = "cancelled";
                await _db.SaveChangesAsync();
            }
        }

        // SubscriptionService.cs (add this helper method inside SubscriptionService)
        //private async Task<DomainSubscription> UpsertSubscriptionAsync(string stripeSubscriptionId,Guid userId, string planType)
        //{
        //    var subscription = await _db.Subscriptions
        //        .FirstOrDefaultAsync(s => s.StripeSubscriptionId == stripeSubscriptionId);

        //    if (subscription == null)
        //    {
        //        Console.WriteLine("🆕 No existing subscription found. Creating new subscription record.");

        //        subscription = new DomainSubscription
        //        {
        //            Id = Guid.NewGuid(),
        //            StripeSubscriptionId = stripeSubscriptionId,
        //            CreatedAt = DateTime.UtcNow,
        //            PlanType=planType,
        //            UserId=userId
                    
        //        };

        //        _db.Subscriptions.Add(subscription);
        //    }

        //    return subscription;
        //}


private async Task<DomainSubscription> UpsertSubscriptionAsync(string stripeSubscriptionId)
{
    // 1) Try existing
    var subscription = await _db.Subscriptions
        .FirstOrDefaultAsync(s => s.StripeSubscriptionId == stripeSubscriptionId);

    if (subscription != null)
        return subscription;

    Console.WriteLine("🔄 Subscription not found in DB—fetching from Stripe to create it.");

    // 2) Fetch from Stripe
    var stripeService = new Stripe.SubscriptionService();
    var stripeSub = await stripeService.GetAsync(stripeSubscriptionId);

    // 3) Extract metadata (must have been set during checkout)
    stripeSub.Metadata.TryGetValue("userId",   out var userIdStr);
    stripeSub.Metadata.TryGetValue("planType", out var planType);

            var userId = Guid.Parse(stripeSub.Metadata["userId"]);

    if (!Guid.TryParse(userIdStr, out var userId) || string.IsNullOrWhiteSpace(planType))
    {
        throw new InvalidOperationException(
            $"Cannot upsert subscription {stripeSubscriptionId}: metadata missing or invalid.");
    }

    // 4) Create new DB record
    subscription = new Domain.Entity.Subscription
    {
        Id                   = Guid.NewGuid(),
        StripeSubscriptionId = stripeSubscriptionId,
        UserId               = userId,
        PlanType             = planType,
        Status               = stripeSub.Status ?? "incomplete",
        CurrentPeriodStart = stripeSub.Items.Data.Max(x => x.CurrentPeriodStart),
        CurrentPeriodEnd = stripeSub.Items.Data.Max(x => x.CurrentPeriodEnd),
    
        CreatedAt            = DateTime.UtcNow,
        UpdatedAt            = DateTime.UtcNow
    };

    _db.Subscriptions.Add(subscription);
    await _db.SaveChangesAsync();

    Console.WriteLine($"💾 Created subscription in DB for {stripeSubscriptionId}");
    return subscription;
}

    }
}
