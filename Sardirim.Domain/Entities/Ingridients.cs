namespace Sardirim.Domain.Entities;

public class Ingredient
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // Örn: "Dana Kıyma", "Kuru Soğan"
    public decimal StockQuantity { get; set; }
    public string Unit { get; set; } = "kg"; // kg, lt, adet, gram
    public decimal UnitCost { get; set; }
    public decimal ReorderThreshold { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
}
