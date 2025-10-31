using System;
using System.ComponentModel.DataAnnotations;

namespace stripeproject.Entity
{
    public class PaymentRequest
    {
        [Key]
        public int Id { get; set; }

        public string StripePaymentId { get; set; } = string.Empty;

        public int Amount { get; set; }

        public string Currency { get; set; } = "inr";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
