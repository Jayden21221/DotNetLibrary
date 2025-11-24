namespace Assignment2.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Review
{
    [Key]
    public int ReviewId { get; set; } 
    public string Content { get; set; } 
    public int Rating { get; set; } // Rating out of 5

    // Foreign keys
    public int UserId { get; set; } 
    public int RestaurantId { get; set; } 

    // Navigation properties
    [ForeignKey("UserId")]
    public User User { get; set; } 

    [ForeignKey("RestaurantId")]
    public Restaurant Restaurant { get; set; } 
}