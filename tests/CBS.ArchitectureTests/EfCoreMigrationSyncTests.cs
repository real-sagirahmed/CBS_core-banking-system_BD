using CBS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CBS.ArchitectureTests;

public class EfCoreMigrationSyncTests
{
    [Fact]
    public void CbsDbContext_ShouldNotHavePendingModelChanges_ForPostgreSql()
    {
        var factory = new CbsDbContextDesignTimeFactory();
        using var context = factory.CreateDbContext([]);

        var hasPending = context.Database.HasPendingModelChanges();
        Assert.False(
            hasPending,
            "CbsDbContext has pending model changes. Run: dotnet ef migrations add <MigrationName> -p src/CBS.Infrastructure -s src/CBS.Infrastructure -o Persistence/Migrations");
    }
}
