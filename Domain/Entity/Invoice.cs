using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class Invoice
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [ForeignKey(nameof(Subscription))]
        public Guid SubscriptionId { get; set; }

        [Required, MaxLength(100)]
        public string StripeInvoiceId { get; set; } = null!;

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal Amount { get; set; }

        [Required, MaxLength(10)]
        public string Currency { get; set; } = "USD";

        [Required, MaxLength(50)]
        public string Status { get; set; } = "open";

        [Required]
        public int AttemptCount { get; set; } = 0;

        public DateTime? PaidAt { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual Subscription Subscription { get; set; } = null!;
    }

}
