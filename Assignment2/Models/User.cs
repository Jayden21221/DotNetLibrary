namespace Assignment2.Models;
using System.ComponentModel.DataAnnotations;

public class User
{
    [Key]
    public int UserId { get; set; } 
    public string Name { get; set; } 
    public string Password { get; set; } 
    public string Email { get; set; } 
    public string Role { get; set; }
    public DateTime DateCreated { get; set; } 
    
    public ICollection<Reservation> Reservations { get; set; } // User can have many reservations
    public ICollection<Review> Reviews { get; set; } // User can leave many reviews
}