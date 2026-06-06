namespace Application.DTOs.DealerDto;

public class UpdateDealerDto
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public decimal Rating { get; set; } = 0;

}