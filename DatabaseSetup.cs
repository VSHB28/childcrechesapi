using Microsoft.EntityFrameworkCore;
using ChildApp_BRD.Data;

namespace ChildApp_BRD
{
    public class DatabaseSetup
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Setting up database...");
            
            var connectionString = "Host=43.243.79.40;Port=5432;Username=postgres;Password=Sa@123;Database=childcrechesdb";
            
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            using var context = new ApplicationDbContext(options);
            
            try 
            {
                Console.WriteLine("Ensuring database is created...");
                context.Database.EnsureCreated();
                Console.WriteLine("Database created successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
            }
        }
    }
}