namespace Sardirim.Domain.Entities
{
    public enum ReservationStatus
    {
        Pending = 0,
        Confirmed = 1,
        Arrived = 2,
        NoShow = 3,
        Cancelled = 4,
        Postponed = 5
    }

    public enum ReservationChannel
    {
        Phone = 0,
        WebPortal = 1,
        MobileApp = 2,
        WalkIn = 3,
        ThirdParty = 4
    }

    public class Reservation
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;
        public int TableId { get; set; }
        public Table Table { get; set; } = null!;
        public int PartySize { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public ReservationStatus Status { get; set; }
        public ReservationChannel Channel { get; set; } = ReservationChannel.Phone;
        public string? PreOrderNotes { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public int CreatedByUserId { get; set; }
        public User CreatedBy { get; set; } = null!;
    }
}
