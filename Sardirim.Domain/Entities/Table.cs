namespace Sardirim.Domain.Entities;

public enum TableStatus
{
    Empty = 0,          // Yeşil
    Occupied = 1,       // Kırmızı
    BillRequested = 2,  // Sarı
    Dirty = 3           // Turuncu
}

public class Table
{
    public int Id { get; set; }
    public string TableNumber { get; set; } = string.Empty; // Örn: "Masa-10", "Teras-2"
    public int Capacity { get; set; }
    public string? Location { get; set; }
    public TableStatus Status { get; set; } = TableStatus.Empty;
    public Guid BranchId { get; set; }
    public Branch Branch { get; set; } = null!;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
