using Assignment2.Data;
using Assignment2.Filter;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment2.Controllers;

[LoginRequired] // apply filter whether is it logged in
public class RestaurantsController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDBContext _context;

    public RestaurantsController(ILogger<HomeController> logger, ApplicationDBContext context)
    {
        _logger = logger;
        _context = context; // Initialize the DbContext
    }
    
    // GET
    public IActionResult Index()
    {
        return View();
    }
    
    public IActionResult Details(int id)
    {
        var restaurant = _context.Restaurants
            .Include(r => r.Reviews)  // Include related reviews
            .FirstOrDefault(r => r.RestaurantId == id);
        
        if (restaurant == null)
        {
            _logger.LogInformation("Restaurant Detail not found.");
            return NotFound();
        }

        return View(restaurant);
    }

}