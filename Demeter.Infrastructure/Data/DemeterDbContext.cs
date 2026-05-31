using Microsoft.EntityFrameworkCore;
using Demeter.Domain.Entities;

namespace Demeter.Infrastructure.Data;

public class DemeterDbContext : DbContext
{
    public DemeterDbContext(DbContextOptions<DemeterDbContext> options)
        : base(options)
    {
    }

    public DbSet<Horta> Hortas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Horta>()
            .Ignore(h => h.Sensores);

        base.OnModelCreating(modelBuilder);
    }
}