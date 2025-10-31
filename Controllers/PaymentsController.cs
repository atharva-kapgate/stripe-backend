using Microsoft.AspNetCore.Mvc;
using Stripe.Checkout;
// inbuild web page lata hai ye 
using stripeproject.Context;
using stripeproject.Entity;
using System.Reflection;

namespace stripeproject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly PaymentContext _context;

        public PaymentsController(PaymentContext context)
        {
            _context = context;
        }



        [HttpPost("create-session")]
        public async Task<IActionResult> CreateSession([FromBody] PaymentRequest request)
        {
            //The settings you send to Stripe when creating a Checkout Session
            var options = new SessionCreateOptions
            {
                // You’re telling Stripe: “I want to accept card payments."
                PaymentMethodTypes = new List<string> { "card" ,"upi" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = request.Currency,
                            UnitAmount = request.Amount,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = "Test Product",
                            },
                        },
                        Quantity = 1,
                    },
                },
                // This is a one-time payment
                Mode = "payment",
                SuccessUrl = "http://localhost:4200/success",
                CancelUrl = "http://localhost:4200/cancel",
            };

            var service = new SessionService();
            Session session = service.Create(options);

            // Save to DB
            // You create a new record to save in your database
            var payment = new PaymentRequest
            //This tracks the payment status and history.-- Paymrnt intentid
            {
                StripePaymentId = session.PaymentIntentId ?? "session_" + session.Id,
                Amount = request.Amount,
                Currency = request.Currency,
                CreatedAt = DateTime.Now
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

           // Stripe gives you a secure, mobile - friendly payment page
            return Ok(new { url = session.Url });
        }
    }
}
