using Microsoft.EntityFrameworkCore;
using stripeproject.Entity;

namespace stripeproject.Context 
{
    public class PaymentContext : DbContext
    {
        public PaymentContext(DbContextOptions<PaymentContext> options) : base(options)
        {
        }

        public DbSet<PaymentRequest> Payments { get; set; }
    }
}
