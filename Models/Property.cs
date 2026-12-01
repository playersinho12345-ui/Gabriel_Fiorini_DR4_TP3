namespace Gabriel_Fiorini_DR4_TP3_.Models;

public class Property
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public DateTime? DeletedAt { get; set; }
}