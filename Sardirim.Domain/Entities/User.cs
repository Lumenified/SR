namespace Sardirim.Domain.Entities;

public enum UserRole
{
    Admin = 1,
    Waiter = 2,       // Garson (Muammer Altın)
    Chef = 3,         // Aşçı (Cemil Altun)
    Cashier = 4,      // Kasiyer (Bekir Hakkıoğlu)
    Accountant = 5    // Muhasebe Müdürü (İsmail Taşdelen)
}

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty; // Örn: "Muammer Altın"
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public int BranchId { get; set; }
    public Branch Branch { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
