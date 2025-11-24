using Assignment2.Models;

namespace Assignment2.Services
{
    public interface IReservationService
    {
        Task<List<Reservation>> GetAllReservationsAsync();
    }
}