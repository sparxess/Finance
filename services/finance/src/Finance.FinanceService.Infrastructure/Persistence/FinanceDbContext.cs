using Finance.FinanceService.Domain.Currencies;
using Finance.FinanceService.Domain.Favorite;
using Microsoft.EntityFrameworkCore;

namespace Finance.FinanceService.Infrastructure.Persistence;

public class FinanceDbContext(DbContextOptions<FinanceDbContext> options) : DbContext(options)
{
    public DbSet<CurrencyRate> Currencies => Set<CurrencyRate>();
    public DbSet<Favorite> Favorites => Set<Favorite>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CurrencyRate>(b =>
        {
            b.ToTable("currency");
            b.HasKey(x => x.Id);
            b.Property(x => x.Name).HasMaxLength(256).IsRequired();
            b.Property(x => x.Rate).HasPrecision(18, 6);
            b.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Favorite>(b =>
        {
            b.ToTable("favorite");
            b.HasKey(x => new { x.UserId, x.CurrencyId });
            b.HasOne<CurrencyRate>()
                .WithMany()
                .HasForeignKey(x => x.CurrencyId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
