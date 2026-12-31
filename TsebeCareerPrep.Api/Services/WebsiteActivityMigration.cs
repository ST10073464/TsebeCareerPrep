using Microsoft.EntityFrameworkCore;
using TsebeCareerPrep.Api.Data;

namespace TsebeCareerPrep.Api.Services;

internal static class WebsiteActivityMigration
{
    public static async Task ApplyAsync(ApplicationDbContext db, ILogger logger)
    {
        // Only the two additive website activity tables are managed here.
        // The transaction-scoped lock serializes startup across replicas.
        await db.Database.ExecuteSqlRawAsync("""
            SET XACT_ABORT ON;
            BEGIN TRANSACTION;
            BEGIN TRY
                DECLARE @lockResult int;
                EXEC @lockResult = sys.sp_getapplock
                    @Resource = N'TsebeCareerPrep.WebsiteActivityMigration',
                    @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 60000;
                IF @lockResult < 0 THROW 50001, 'Could not acquire migration lock.', 1;
                IF OBJECT_ID(N'dbo.__EFMigrationsHistory', N'U') IS NULL
                    THROW 50002, 'Migration history is missing.', 1;

                IF OBJECT_ID(N'dbo.UserSuggestions', N'U') IS NULL
                    CREATE TABLE dbo.UserSuggestions (
                        Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_UserSuggestions PRIMARY KEY,
                        Message nvarchar(2000) NOT NULL,
                        UserId nvarchar(450) NULL,
                        SubmittedUtc datetime2 NOT NULL,
                        Status nvarchar(20) NOT NULL
                    );
                IF OBJECT_ID(N'dbo.WebsiteActivities', N'U') IS NULL
                    CREATE TABLE dbo.WebsiteActivities (
                        Id bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_WebsiteActivities PRIMARY KEY,
                        VisitorId nvarchar(80) NOT NULL,
                        UserId nvarchar(450) NULL,
                        ActivityType nvarchar(30) NOT NULL,
                        PagePath nvarchar(300) NOT NULL,
                        OccurredUtc datetime2 NOT NULL
                    );

                -- Verify the required columns before recording the migration.
                IF COL_LENGTH('dbo.UserSuggestions', 'Id') IS NULL
                    OR COL_LENGTH('dbo.UserSuggestions', 'Message') IS NULL
                    OR COL_LENGTH('dbo.UserSuggestions', 'UserId') IS NULL
                    OR COL_LENGTH('dbo.UserSuggestions', 'SubmittedUtc') IS NULL
                    OR COL_LENGTH('dbo.UserSuggestions', 'Status') IS NULL
                    OR COL_LENGTH('dbo.WebsiteActivities', 'Id') IS NULL
                    OR COL_LENGTH('dbo.WebsiteActivities', 'VisitorId') IS NULL
                    OR COL_LENGTH('dbo.WebsiteActivities', 'UserId') IS NULL
                    OR COL_LENGTH('dbo.WebsiteActivities', 'ActivityType') IS NULL
                    OR COL_LENGTH('dbo.WebsiteActivities', 'PagePath') IS NULL
                    OR COL_LENGTH('dbo.WebsiteActivities', 'OccurredUtc') IS NULL
                    THROW 50003, 'Website activity schema is incomplete.', 1;

                IF NOT EXISTS (SELECT 1 FROM dbo.__EFMigrationsHistory
                    WHERE MigrationId = N'20261201122955_AddWebsiteActivityAndSuggestions')
                    INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion)
                    VALUES (N'20261201122955_AddWebsiteActivityAndSuggestions', N'8.0.22');
                COMMIT TRANSACTION;
            END TRY
            BEGIN CATCH
                IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
                THROW;
            END CATCH;
            """);
        logger.LogInformation("Website activity schema is available.");
    }
}
