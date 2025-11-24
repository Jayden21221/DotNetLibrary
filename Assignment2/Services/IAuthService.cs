using Assignment2.Models;

namespace Assignment2.Services
{
    public interface IAuthService
    {
        Task<User> AuthenticateUserAsync(LoginViewModel model);
    }
}