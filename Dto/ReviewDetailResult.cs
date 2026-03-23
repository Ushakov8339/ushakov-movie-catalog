namespace CollectionsOopExample.Dto;

public class ReviewDetailResult
{
    public string UserName { get; set; } = "";
    public int Rating { get; set; }
    public string Text { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}