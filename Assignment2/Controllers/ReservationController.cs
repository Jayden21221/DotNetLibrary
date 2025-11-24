using Assignment2.Data;
using Assignment2.Filter;
using Assignment2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment2.Controllers;

[LoginRequired] // apply filter whether is it logged in
public class ReservationController : Controller
{
    private readonly ApplicationDBContext _context;
    private readonly ILogger<HomeController> _logger;

    public ReservationController(ILogger<HomeController> logger, ApplicationDBContext context)
    {
        _logger = logger;
        _context = context;
    }
    
    public IActionResult ShowAllReservations()
    {
        var userId = HttpContext.Session.GetString("UserId");

        List<Reservation> reservations = _context.Reservations
            .Include(r => r.Restaurant)
            .Where(r => r.UserId == int.Parse(userId)) // Filter by UserId
            .OrderBy(r => r.ReservationDate) // Sort by ReservationDate
            .ToList(); // Use of Generics
            
        return View(reservations);
    }

    public IActionResult MakeReservation(int restaurantId)
    {
        ViewBag.RestaurantId = restaurantId;
        ViewBag.UserId = GetCurrentUserId(); // get current user id
        return View();
    }

    [HttpPost]
    public IActionResult Create(ReservationViewModel viewModel)
    {
        if (!ModelState.IsValid) // Input validations
        {
            ViewBag.RestaurantId = viewModel.RestaurantId;
            ViewBag.UserId = GetCurrentUserId();
            return View("MakeReservation", viewModel);
        }
        if (!viewModel.IsValid()) // Use IsValid method for validation
        {
            ViewBag.RestaurantId = viewModel.RestaurantId;
            ViewBag.UserId = GetCurrentUserId();
            ModelState.AddModelError(nameof(viewModel.ReservationDate), "The time has already passed."); // Show error msg
            return View("MakeReservation", viewModel); // Return to view with errors
        }

        var reservation = new Reservation
        {
            RestaurantId = viewModel.RestaurantId,
            ReservationDate = viewModel.ReservationDate,
            NumberOfPeople = viewModel.NumberOfPeople,
            UserId = viewModel.UserId
        };

        _context.Reservations.Add(reservation);
        _context.SaveChanges();
        return RedirectToAction("Index", "Home");
    }
    
    [HttpGet]
    public IActionResult UpdateReservation(int id) // use of overloading
    {
        var reservation = _context.Reservations
            .Include(r => r.Restaurant)
            .FirstOrDefault(r => r.ReservationId == id);

        if (reservation == null)
        {
            _logger.LogInformation($"Reservation with ID {id} not found.");
            return NotFound();
        }
        
        ViewBag.ReservationId = reservation.ReservationId;
        ReservationViewModel reservationViewModel = new ReservationViewModel(reservation.RestaurantId, reservation.ReservationDate, reservation.NumberOfPeople, reservation.UserId);
        
        return View(reservationViewModel);
    }
    
    [HttpPost]
    public IActionResult UpdateReservation(int reservationId, ReservationViewModel reservationViewModel) 
    {
        // Validate the model state before proceeding
        if (!ModelState.IsValid)
        {
            ViewBag.ReservationId = reservationId; // Keep the reservation ID for the view
            return View(reservationViewModel); // Return the view with the invalid model
        }

        // Validate the reservation date to ensure it's in the future
        if (!reservationViewModel.IsValid())
        {
            ViewBag.ReservationId = reservationId; // Keep the reservation ID for the view
            ModelState.AddModelError(nameof(reservationViewModel.ReservationDate), "The time has already passed."); // Show error message
            return View(reservationViewModel); // Return the view with the error
        }
    
        // Retrieve the existing reservation from the database
        var existingReservation = _context.Reservations
            .FirstOrDefault(r => r.ReservationId == reservationId);
        
        if (existingReservation != null)
        {
            // Update the fields with new values from the ViewModel
            existingReservation.ReservationDate = reservationViewModel.ReservationDate;
            existingReservation.NumberOfPeople = reservationViewModel.NumberOfPeople;
        
            // Save the changes to the database
            _context.SaveChanges();

            // Redirect to the home page after successful update
            return RedirectToAction("Index", "Home");
        }

        // If the reservation does not exist, return the view with the current ViewModel
        ViewBag.ReservationId = reservationId; // Keep the reservation ID for the view
        return View(reservationViewModel); // Return the view with the existing ViewModel
    }

    private int GetCurrentUserId()
    {
        var userIdString = HttpContext.Session.GetString("UserId");
    
        if (int.TryParse(userIdString, out int userId)) // error handling
        {
            return userId;
        }
    
        return 0;
    }
}
