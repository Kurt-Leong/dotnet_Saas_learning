using Microsoft.EntityFrameworkCore;


public class SalonBookingDbContext : DbContext
{
    public SalonBookingDbContext(DbContextOptions<SalonBookingDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
}