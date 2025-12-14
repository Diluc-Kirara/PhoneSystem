using Microsoft.EntityFrameworkCore;
using PhoneSystem.Domain.Entities;
using PhoneSystem.Infrastructure.Persistence.Configurations;

namespace PhoneSystem.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Phone> Phones { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new PhoneConfiguration());
    }
}
