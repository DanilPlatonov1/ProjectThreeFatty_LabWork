using Microsoft.EntityFrameworkCore;
using ThreeFatMenContracts.Infrastructure;
using ThreeFatMenDatabase.Models;

namespace ThreeFatMenDatabase;

public class ThreeFatMenDbContext(IConfigurationDatabase configurationDatabase) : DbContext
{
    private readonly IConfigurationDatabase? _configurationDatabase = configurationDatabase;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql(_configurationDatabase?.ConnectionString,
            o => o.SetPostgresVersion(14, 0));
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Client>()
            .HasIndex(x => x.PhoneNumber)
            .IsUnique();

        modelBuilder.Entity<Client>()
            .HasIndex(x => x.Email)
            .IsUnique();

        modelBuilder.Entity<Ingredient>()
            .HasIndex(x => x.Name)
            .IsUnique();

        modelBuilder.Entity<Lunch>()
            .HasIndex(x => x.Name)
            .IsUnique();

        modelBuilder.Entity<OrderItem>()
            .HasKey(x => new { x.OrderId, x.LunchId });

        modelBuilder.Entity<LunchIngredient>()
            .HasKey(x => new { x.LunchId, x.IngredientId });

        modelBuilder.Entity<IngredientWriteOff>()
            .HasIndex(x => x.OrderId);

        modelBuilder.Entity<IngredientWriteOff>()
            .HasIndex(x => x.IngredientId);

        modelBuilder.Entity<IngredientWriteOff>()
            .HasIndex(x => x.WriteOffDate);

        modelBuilder.Entity<Discount>()
            .HasIndex(x => new { x.ClientId, x.ValidFrom, x.ValidTo });

        modelBuilder.Entity<LunchPriceHistory>()
            .HasIndex(x => x.LunchId);

        modelBuilder.Entity<LunchPriceHistory>()
            .HasIndex(x => x.ChangeDate);

        modelBuilder.Entity<LunchIngredient>()
            .HasOne(li => li.Lunch)
            .WithMany(l => l.LunchIngredients)
            .HasForeignKey(li => li.LunchId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LunchIngredient>()
            .HasOne(li => li.Ingredient)
            .WithMany(i => i.LunchIngredients)
            .HasForeignKey(li => li.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .HasOne(oi => oi.Lunch)
            .WithMany(l => l.OrderItems)
            .HasForeignKey(oi => oi.LunchId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<IngredientWriteOff>()
            .HasOne(iw => iw.Order)
            .WithMany(o => o.WriteOffs)
            .HasForeignKey(iw => iw.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<IngredientWriteOff>()
            .HasOne(iw => iw.Ingredient)
            .WithMany(i => i.WriteOffs)
            .HasForeignKey(iw => iw.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Discount>()
            .HasOne(d => d.Client)
            .WithMany(c => c.Discounts)
            .HasForeignKey(d => d.ClientId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<LunchPriceHistory>()
            .HasOne(h => h.Lunch)
            .WithMany(l => l.PriceHistory)
            .HasForeignKey(h => h.LunchId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public DbSet<Client> Clients { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Lunch> Lunches { get; set; }
    public DbSet<LunchIngredient> LunchIngredients { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<Discount> Discounts { get; set; }
    public DbSet<IngredientWriteOff> IngredientWriteOffs { get; set; }
    public DbSet<LunchPriceHistory> LunchPriceHistories { get; set; }
}