using Microsoft.EntityFrameworkCore;
using TrackMyCar.Core.Models;

namespace TrackMyCar.Data.Context;

public class TrackMyCarDbContext : DbContext
{
    public TrackMyCarDbContext(
        DbContextOptions<TrackMyCarDbContext> options)
        : base(options)
    {
    }

    public DbSet<Car> Cars => Set<Car>();

    public DbSet<FuelEntry> FuelEntries => Set<FuelEntry>();

    public DbSet<ServiceEntry> ServiceEntries => Set<ServiceEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Car>(entity =>
        {
            entity.HasKey(car => car.Id);

            entity.Property(car => car.Brand)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(car => car.Model)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(car => car.LicensePlate)
                .IsRequired()
                .HasMaxLength(20);

            entity.HasIndex(car => car.LicensePlate)
                .IsUnique();

            entity.Ignore(car => car.DisplayName);

            entity.HasMany(car => car.FuelEntries)
                .WithOne()
                .HasForeignKey(entry => entry.CarId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(car => car.ServiceEntries)
                .WithOne()
                .HasForeignKey(entry => entry.CarId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<FuelEntry>(entity =>
        {
            entity.HasKey(entry => entry.Id);

            entity.Property(entry => entry.TotalPrice)
                .HasPrecision(18, 2);

            entity.Ignore(entry => entry.PricePerLiter);
        });

        modelBuilder.Entity<ServiceEntry>(entity =>
        {
            entity.HasKey(entry => entry.Id);

            entity.Property(entry => entry.Description)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(entry => entry.Cost)
                .HasPrecision(18, 2);
        });
    }
}
