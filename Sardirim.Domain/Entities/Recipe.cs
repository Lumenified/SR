namespace Sardirim.Domain.Entities;

public class Recipe
{
    public int Id { get; set; }
    
    // Hangi yemek için?
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    // Hangi malzemeden düşecek?
    public int IngredientId { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
    
    // Ne kadar düşecek? (Örn: 0.250 kg et veya 0.050 kg soğan)
    public decimal QuantityRequired { get; set; } 
}