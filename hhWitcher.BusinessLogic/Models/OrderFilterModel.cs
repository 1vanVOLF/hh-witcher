namespace hhWitcher.BusinessLogic.Models;

public class OrderFilterModel
{
    public string? SearchText { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Location { get; set; }
}