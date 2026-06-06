namespace Domain.Entities;

public class Dealer
{
    public int Id { get; set; }
    
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public decimal Rating { get; set; } = 0;
    
    public int CityId { get; set; }

    
    public City City { get; set; } = null!;
    public ICollection<Car> Cars { get; set; } = new List<Car>();
}