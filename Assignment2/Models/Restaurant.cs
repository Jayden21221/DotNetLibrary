namespace Assignment2.Models;
using System.ComponentModel.DataAnnotations;

public class Restaurant
{
    [Key]
    public int RestaurantId { get; set; } 
    public string Name { get; set; } 
    public string Location { get; set; } 
    public string Cuisine { get; set; } 
    public string ImagePath { get; set; } 
    public double Rating { get; set; } // Average rating based on reviews

    // Navigation properties
    public ICollection<Reservation> Reservations { get; set; } // Restaurant can have many reservations
    public ICollection<Review> Reviews { get; set; } // Restaurant can have many reviews
}