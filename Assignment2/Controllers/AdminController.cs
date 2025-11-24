using Microsoft.AspNetCore.Mvc;
using Assignment2.Filter;
using Assignment2.Services;

namespace Assignment2.Controllers
{
    [LoginRequired] // apply filter whether is it logged in
    public class AdminController : Controller
    {
        private readonly IReservationService _reservationService;

        public AdminController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        // GET: Admin/ShowAllReservations
        public async Task<IActionResult> Admin()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            if (userRole == "Admin")
            {
                var orderedReservations = await _reservationService.GetAllReservationsAsync();
                return View(orderedReservations);
            }
            return RedirectToAction("Index", "Home");
        }
    }
}