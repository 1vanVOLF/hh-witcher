namespace hhWitcher.BusinessLogic.Models;

public class ReviewModel
{
    public Guid Id { get; set; }
    public int Rating { get; set; }
    public string Text { get; set; } = string.Empty;
    public string PhotoUrl { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
}