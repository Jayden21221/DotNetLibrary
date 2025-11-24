namespace Assignment2.Models;

public class ReviewModel
{
    public int RestaurantId { get; set; }
    public string RestaurantName { get; set; }
    public int UserId { get; set; }
    public int Rating { get; set; }
    public string Content { get; set; }
}