namespace Sardirim.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Örn: "Adana Kebap"
    public string Category { get; set; } = string.Empty; // Örn: "Ana Yemekler", "İçecekler"
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; } // Satış fiyatı
    public decimal CostPrice { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsAvailable { get; set; } = true;

    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
