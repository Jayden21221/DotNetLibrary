using Microsoft.EntityFrameworkCore;
using Assignment2.Data;
using Assignment2.Models;

namespace Assignment2.Services
{
    public class ReservationService : IReservationService
    {
        private readonly ApplicationDBContext _context;

        public ReservationService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<Reservation>> GetAllReservationsAsync()
        {
            // Anonymous method with LINQ using Lambda expression
            return await _context.Reservations
                .Include(r => r.Restaurant)
                .OrderBy(reservation => reservation.ReservationDate)
                .ToListAsync();
        }
    }
}