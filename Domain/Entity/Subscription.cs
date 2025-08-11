using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class Subscription
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [ForeignKey(nameof(User))]
        public Guid UserId { get; set; }

        [MaxLength(100)]
        public string? StripeSubscriptionId { get; set; }

        [Required, MaxLength(50)]
        public string PlanType { get; set; } = null!;

        [Required, MaxLength(50)]
        public string Status { get; set; } = "incomplete";

        [Required]
        public DateTime CurrentPeriodStart { get; set; }

        [Required]
        public DateTime CurrentPeriodEnd { get; set; }

        public DateTime? CancelAt { get; set; }
        public DateTime? CanceledAt { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public virtual User User { get; set; } = null!;

        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        public virtual ICollection<SubscriptionAuditLog> AuditLogs { get; set; } = new List<SubscriptionAuditLog>();
    }

}
        