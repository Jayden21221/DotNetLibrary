using Microsoft.EntityFrameworkCore;
using Assignment2.Models;

namespace Assignment2.Data;

public class ApplicationDBContext : DbContext
{
    public DbSet<User> User { get; set; }
    public DbSet<Restaurant> Restaurants { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<Review> Reviews { get; set; }
    
    public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
        : base(options)
    {
    }
    
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddDbContext<ApplicationDBContext>(options =>
            options.UseSqlite("Data Source=database.db"));
    }
}