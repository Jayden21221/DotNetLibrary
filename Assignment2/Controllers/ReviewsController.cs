using Microsoft.AspNetCore.Mvc;
using Assignment2.Data;
using Assignment2.Filter;
using Assignment2.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment2.Controllers
{
    [LoginRequired] // apply filter whether is it logged in
    public class ReviewsController : Controller
    {
        private readonly ApplicationDBContext _context;
        private readonly ILogger<HomeController> _logger;

        public ReviewsController(ILogger<HomeController> logger, ApplicationDBContext context)
        {
            _logger = logger;
            _context = context;
        }

        // GET: Reviews/CreateReview
        public IActionResult CreateReview(int restaurantId)
        {
            var restaurant = _context.Restaurants.Find(restaurantId);
            if (restaurant == null)
            {
                return NotFound(); // Handle the case where the restaurant is not found
            }

            ReviewModel reviewModel = new ReviewModel
            {
                RestaurantId = restaurantId,
                RestaurantName = restaurant.Name
            };
            
            ViewBag.UserId = GetCurrentUserId();

            return View(reviewModel);
        }

        // POST: Reviews/CreateReview
        [HttpPost]
        public async Task<IActionResult> CreateReview(ReviewModel reviewModel)
        {
            if (ModelState.IsValid)
            {
                Review review = new Review{
                    Content = reviewModel.Content,
                    Rating = reviewModel.Rating,
                    UserId = reviewModel.UserId,
                    RestaurantId = reviewModel.RestaurantId
                };

                _context.Add(review);
                await _context.SaveChangesAsync();
                
                // Update the restaurant's average rating
                var restaurant = await _context.Restaurants
                    .Include(r => r.Reviews)
                    .FirstOrDefaultAsync(r => r.RestaurantId == reviewModel.RestaurantId);

                if (restaurant != null)
                {
                    // Calculate the new average rating
                    restaurant.Rating = Math.Round(restaurant.Reviews.Average(r => r.Rating), 2);

                    // Save the updated restaurant details
                    _context.Restaurants.Update(restaurant);
                    await _context.SaveChangesAsync();
                }


                return RedirectToAction("Index", "Home");
            }
            
            return View(reviewModel);
        }

        public IActionResult WholeReview(int RestaurantId)
        {
            var restaurant = _context.Restaurants
                .Include(r => r.Reviews)  // Include related reviews
                .FirstOrDefault(r => r.RestaurantId == RestaurantId);
        
            if (restaurant == null)
            {
                _logger.LogInformation("Restaurant Detail not found.");
                return NotFound();
            }

            return View(restaurant);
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
}