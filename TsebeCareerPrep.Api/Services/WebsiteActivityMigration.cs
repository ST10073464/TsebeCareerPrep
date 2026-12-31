using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using TsebeCareerPrep.Api.Data;

namespace TsebeCareerPrep.Api.Services;

internal static class WebsiteActivityMigration
{
    private const string MigrationId = "20261201122955_AddWebsiteActivityAndSuggestions";
    private const string LockName = "TsebeCareerPrep.WebsiteActivityMigration";

    public static async Task ApplyAsync(ApplicationDbContext db, ILogger logger)
    {
        await db.Database.OpenConnectionAsync();
        var connection = db.Database.GetDbConnection();
        var locked = false;

        try
        {
            await using (var acquire = connection.CreateCommand())
            {
                acquire.CommandText = """
                    DECLARE @result int;
                    EXEC @result = sys.sp_getapplock
                        @Resource = N'TsebeCareerPrep.WebsiteActivityMigration',
                        @LockMode = 'Exclusive', @LockOwner = 'Session', @LockTimeout = 60000;
                    SELECT @result;
                    """;
                locked = Convert.ToInt32(await acquire.ExecuteScalarAsync()) >= 0;
            }

            if (!locked)
                throw new InvalidOperationException("Could not acquire the website activity migration lock.");

            var applied = (await db.Database.GetAppliedMigrationsAsync()).ToArray();
            if (applied.Contains(MigrationId))
            {
                logger.LogInformation("Website activity migration is already applied.");
                return;
            }

            var known = db.Database.GetMigrations().ToArray();
            var pending = (await db.Database.GetPendingMigrationsAsync()).ToArray();
            if (applied.Except(known).Any() || pending.Length != 1 || pending[0] != MigrationId)
                throw new InvalidOperationException("Website activity migration was not applied because the database migration history differs from the expected history.");

            await db.GetService<IMigrator>().MigrateAsync(MigrationId);
            logger.LogInformation("Website activity migration applied successfully.");
        }
        finally
        {
            try
            {
                if (locked)
                {
                    await using var release = connection.CreateCommand();
                    release.CommandText = "EXEC sys.sp_releaseapplock @Resource = N'" + LockName + "', @LockOwner = 'Session';";
                    await release.ExecuteNonQueryAsync();
                }
            }
            finally
            {
                await db.Database.CloseConnectionAsync();
            }
        }
    }
}