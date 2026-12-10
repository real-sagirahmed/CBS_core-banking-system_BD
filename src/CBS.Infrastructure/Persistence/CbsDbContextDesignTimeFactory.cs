using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CBS.Infrastructure.Persistence;

// ARCHITECTURAL INTENT: Design-time factory is locked to Npgsql (PostgreSQL) so that
// `dotnet ef migrations add` always generates PostgreSQL-compatible migrations,
// even when local development/tests default to In-Memory SQLite.
public sealed class CbsDbContextDesignTimeFactory : IDesignTimeDbContextFactory<CbsDbContext>
{
    public CbsDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<CbsDbContext>();
        optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=cbs_design_time;Username=postgres;Password=postgres");
        return new CbsDbContext(optionsBuilder.Options);
    }
}
