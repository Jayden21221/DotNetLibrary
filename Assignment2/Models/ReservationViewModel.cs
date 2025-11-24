namespace Assignment2.Models;

public class ReservationViewModel
{
    public int RestaurantId { get; set; }
    public DateTime ReservationDate { get; set; }
    public int NumberOfPeople { get; set; }
    public int UserId { get; set; }
    
    // Parameterless constructor
    public ReservationViewModel() { }
    
    // Constructor with all parameters
    public ReservationViewModel(int restaurantId, DateTime reservationDate, int numberOfPeople, int userId)
    {
        RestaurantId = restaurantId;
        ReservationDate = reservationDate;
        NumberOfPeople = numberOfPeople;
        UserId = userId;
    }

    
    public bool IsValid() 
    {
        // Validation logic for Reservation
        return ReservationDate > DateTime.Now;
    }
}