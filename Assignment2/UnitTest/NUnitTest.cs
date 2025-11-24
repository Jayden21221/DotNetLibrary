using Assignment2.Data;
using Assignment2.Models;
using Assignment2.Services;
using NUnit.Framework;
using Microsoft.EntityFrameworkCore;

namespace Assignment2.UnitTest;

[TestFixture]
[TestOf(typeof(NUnitTest))]
public class NUnitTest
{
    private ApplicationDBContext _context;
    private IAuthService _authService;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<ApplicationDBContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;

        _context = new ApplicationDBContext(options);
        _authService = new AuthService(_context);

        // Clear existing data before adding new test data
        _context.Database.EnsureDeleted(); // Deletes the existing database
        _context.Database.EnsureCreated(); // Creates a new empty database

        // Add test data in db
        var testUser = new User()
        {
            UserId = 1,
            Email = "test@example.com",
            Password = "Password123",
            Name = "Test User",
            Role = "Admin"
        };
        _context.User.Add(testUser);
        _context.SaveChanges();
    }

    [Test]
    public async Task AUTHENTICATE_USER_WITH_VALID_INFO()
    {
        var loginModel = new LoginViewModel
        {
            Email = "test@example.com",
            Password = "Password123"
        };

        var result = await _authService.AuthenticateUserAsync(loginModel);

        Assert.IsNotNull(result);
        Assert.AreEqual("test@example.com", result.Email);
    }
        
    [Test]
    public async Task AUTHENTICATE_USER_WITH_INVALID_INFO()
    {
        var loginModel = new LoginViewModel
        {
            Email = "test@example.com",
            Password = "WrongPassword"
        };

        var result = await _authService.AuthenticateUserAsync(loginModel);

        Assert.IsNull(result);
    }
}