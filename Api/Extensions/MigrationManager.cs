using Api.Context;
using Microsoft.EntityFrameworkCore;

namespace Api.Extensions;

public static class MigrationManager
{
    public static void ApplyMigrations(this WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            var appDb = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hangDb = scope.ServiceProvider.GetRequiredService<HangfireDbContext>();
            appDb.Database.Migrate();
            hangDb.Database.Migrate();
        }
    }
}