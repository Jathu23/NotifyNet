using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NotifyNet.EFCore.Context;

/// <summary>
/// Design-time factory used by EF Core tooling (dotnet ef migrations).
/// Not used at runtime.
/// </summary>
internal sealed class NotifyNetDbContextFactory : IDesignTimeDbContextFactory<NotifyNetDbContext>
{
    public NotifyNetDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<NotifyNetDbContext>()
            .UseSqlServer(
                "Server=.;Database=NotifyNet_Dev;Trusted_Connection=True;TrustServerCertificate=True;",
                sql => sql.MigrationsHistoryTable("__NotifyNetMigrationsHistory"))
            .Options;

        return new NotifyNetDbContext(options);
    }
}
