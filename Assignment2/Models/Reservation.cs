namespace Assignment2.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class Reservation
{
    [Key]
    public int ReservationId { get; set; } 

    [Required(ErrorMessage = "Reservation date is required.")]
    [DataType(DataType.DateTime)]
    public DateTime ReservationDate { get; set; } 

    [Required(ErrorMessage = "Number of people is required.")]
    [Range(1, 100, ErrorMessage = "Number of people must be between 1 and 100.")]
    public int NumberOfPeople { get; set; } 

    // Foreign keys
    [Required]
    public int UserId { get; set; } 

    [Required]
    public int RestaurantId { get; set; } 
    
    // Navigation property for Restaurant
    [ForeignKey("RestaurantId")]
    public Restaurant Restaurant { get; set; }
    
    public bool IsValid() 
    {
        return ReservationDate > DateTime.Now;
    }
}
