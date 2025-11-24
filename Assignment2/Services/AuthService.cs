using Assignment2.Data;
using Assignment2.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment2.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDBContext _context;

        public AuthService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<User> AuthenticateUserAsync(LoginViewModel model)
        {
            // Find the user by email
            var user = await _context.User.FirstOrDefaultAsync(u => u.Email == model.Email);
            if (user != null && user.Password == model.Password)
            {
                return user; // Return user if authentication is successful
            }
            return null; // Return null if authentication fails
        }
    }
}