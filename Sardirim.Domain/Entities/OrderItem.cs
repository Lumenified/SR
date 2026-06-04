using System;

namespace Sardirim.Domain.Entities
{
    public enum PriorityLevel
    {
        Normal = 0,
        Urgent = 1
    }

    public enum OrderItemStatus
    {
        Pending = 0,
        Preparing = 1,
        Ready = 2,
        Served = 3,
        Cancelled = 4
    }

    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public string? Notes { get; set; }
        public PriorityLevel Priority { get; set; } = PriorityLevel.Normal;
        public OrderItemStatus Status { get; set; } = OrderItemStatus.Pending;
        public DateTime CreatedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
