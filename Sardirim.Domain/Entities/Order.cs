using System;
using System.Collections.Generic;

namespace Sardirim.Domain.Entities
{
    public enum OrderStatus
    {
        Pending = 0,
        InProgress = 1,
        ReadyForPickup = 2,
        Completed = 3,
        Cancelled = 4
    }

    public enum PaymentStatus
    {
        Unpaid = 0,
        Partial = 1,
        Paid = 2,
        Refunded = 3
    }

    public class Order
    {
        public int Id { get; set; }
        public int TableId { get; set; }
        public Table Table { get; set; } = null!;
        public int WaiterUserId { get; set; }
        public User Waiter { get; set; } = null!;
        public Guid BranchId { get; set; }
        public Branch Branch { get; set; } = null!;
        public string? Notes { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;
        public decimal TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
