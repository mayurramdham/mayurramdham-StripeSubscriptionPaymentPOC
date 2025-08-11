using AppCore.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;
using System.IO;
using System.Threading.Tasks;

namespace CRUDWithOnionArchitecture.Controllers
{
    [Route("api/webhooks/stripe")]
    [ApiController]
    public class StripeWebhookController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly ISubscriptionService _subscriptionService;
        public StripeWebhookController(IConfiguration config, ISubscriptionService subscriptionService)
        {
            _config = config;
            _subscriptionService = subscriptionService;
        }

        //[HttpPost]
        //public async Task<IActionResult> Index()
        //{
        //    var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
        //    var stripeSignature = Request.Headers["Stripe-Signature"];
        //    var webhookSecret = _config["Stripe:WebhookSecret"]; // whsec_...

        //    Event stripeEvent;

        //    try
        //    {
        //        stripeEvent = EventUtility.ConstructEvent(
        //            json,
        //            stripeSignature,
        //            webhookSecret,
        //            throwOnApiVersionMismatch: false // 👈 add this flag
        //        );
        //    }
        //    catch (StripeException e)
        //    {
        //        return BadRequest($"Webhook Error: {e.Message}");
        //    }


        //    // Handle subscription events
        //    switch (stripeEvent.Type)
        //    {
        //        case EventTypes.CheckoutSessionCompleted:
        //            Console.WriteLine("Handling checkout.session.completed");
        //            var session = stripeEvent.Data.Object as Session;
        //            await _subscriptionService.ProcessCheckoutCompletedAsync(session);
        //            break;

        //        case EventTypes.InvoicePaid:
        //            var invoice = stripeEvent.Data.Object as Invoice;
        //            await _subscriptionService.ProcessInvoicePaidAsync(invoice);
        //            break;

        //        case EventTypes.CustomerSubscriptionDeleted:
        //            var deletedSub = stripeEvent.Data.Object as Subscription;
        //            await _subscriptionService.ProcessSubscriptionCancelledAsync(deletedSub);
        //            break;
        //    }

        //    return Ok();
        //}



        [HttpPost]
        public async Task<IActionResult> Index()
        {
            try
            {
                var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
                var stripeSignature = Request.Headers["Stripe-Signature"];
                var webhookSecret = _config["Stripe:WebhookSecret"];
                Event stripeEvent;

                try
                {
                    stripeEvent = EventUtility.ConstructEvent(
                        json,
                        stripeSignature,
                        webhookSecret,
                        throwOnApiVersionMismatch: false // 👈 add this flag
                    );
                }
                catch (StripeException e)
                {
                    return BadRequest($"Webhook Error: {e.Message}");
                }

                Console.WriteLine($"Webhook received: {stripeEvent.Type}");

                switch (stripeEvent.Type)
                {
                    case EventTypes.CheckoutSessionCompleted:
                        var session = stripeEvent.Data.Object as Session;
                        Console.WriteLine($"Session ID: {session?.Id}");
                        await _subscriptionService.ProcessCheckoutCompletedAsync(session);
                        break;

                    case EventTypes.InvoicePaid:
                        var invoice = stripeEvent.Data.Object as Invoice;
                        Console.WriteLine($"Invoice ID: {invoice?.Id}");
                        await _subscriptionService.ProcessInvoicePaidAsync(invoice);
                        break;

                    case EventTypes.CustomerSubscriptionDeleted:
                        var subscription = stripeEvent.Data.Object as Subscription;
                        Console.WriteLine($"Subscription Deleted: {subscription?.Id}");
                        await _subscriptionService.ProcessSubscriptionCancelledAsync(subscription);
                        break;

                    default:
                        Console.WriteLine("Unhandled event type: " + stripeEvent.Type);
                        break;
                }

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Webhook error: " + ex.Message);
                Console.WriteLine(ex.StackTrace);
                return StatusCode(500, $"Webhook handler failed: {ex.Message}");
            }
        }
    }
}
