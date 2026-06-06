namespace Domain.Entities;

public class City
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    public string? Region { get; set; }
    public string Country { get; set; } = string.Empty;

    
    public ICollection<Dealer> Dealers { get; set; } = new List<Dealer>();
}