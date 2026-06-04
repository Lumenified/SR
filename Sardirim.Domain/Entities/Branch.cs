using System;
using System.Collections.Generic;

namespace Sardirim.Domain.Entities
{
    public class Branch
    {
        public Guid Id { get; set; }
        public string BranchCode { get; set; } = string.Empty;
        public required string Name { get; set; }
        public required string Address { get; set; }
        public required string StaticIP { get; set; }
        public bool IsActive { get; set; } = true;

        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<Table> Tables { get; set; } = new List<Table>();
        public ICollection<Order> Orders { get; set; } = new List<Order>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
