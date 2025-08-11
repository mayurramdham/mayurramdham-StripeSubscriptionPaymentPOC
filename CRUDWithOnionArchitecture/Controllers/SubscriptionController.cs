using AppCore.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CRUDWithOnionArchitecture.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionController : ControllerBase
    {
        private readonly IStripeService _stripeService;

        public SubscriptionController(IStripeService stripeService)
        {
            _stripeService = stripeService;
        }

        [HttpPost("create-checkout-session")]
        public async Task<IActionResult> CreateCheckoutSession([FromBody] CreateCheckoutRequest request)
        {
            var userId = Guid.Parse("d3a6c661-05cb-43b4-8d0a-c79ad1f4422b"); /* get from JWT or request.UserId if admin */;
            var url = await _stripeService.CreateCheckoutSessionAsync(userId, request.PlanType);
            return Ok(new { checkoutUrl = url });
        }
    }

    public class CreateCheckoutRequest
    {
        public string PlanType { get; set; } = null!;
    }
}
