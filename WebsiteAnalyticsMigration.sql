IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110144714_InitialCreate'
)
BEGIN
    CREATE TABLE [InterviewCategories] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_InterviewCategories] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110144714_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261110144714_InitialCreate', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110151527_AddInterviewQuestions'
)
BEGIN
    CREATE TABLE [InterviewQuestions] (
        [Id] int NOT NULL IDENTITY,
        [QuestionText] nvarchar(1000) NOT NULL,
        [SuggestedAnswer] nvarchar(2000) NULL,
        [DifficultyLevel] nvarchar(30) NOT NULL,
        [IsActive] bit NOT NULL,
        [InterviewCategoryId] int NOT NULL,
        CONSTRAINT [PK_InterviewQuestions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InterviewQuestions_InterviewCategories_InterviewCategoryId] FOREIGN KEY ([InterviewCategoryId]) REFERENCES [InterviewCategories] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110151527_AddInterviewQuestions'
)
BEGIN
    CREATE INDEX [IX_InterviewQuestions_InterviewCategoryId] ON [InterviewQuestions] ([InterviewCategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110151527_AddInterviewQuestions'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261110151527_AddInterviewQuestions', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110154028_AddInterviewSessionsAndResponses'
)
BEGIN
    CREATE TABLE [InterviewSessions] (
        [Id] int NOT NULL IDENTITY,
        [InterviewCategoryId] int NOT NULL,
        [StartedAt] datetime2 NOT NULL,
        [CompletedAt] datetime2 NULL,
        [Status] nvarchar(30) NOT NULL,
        CONSTRAINT [PK_InterviewSessions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InterviewSessions_InterviewCategories_InterviewCategoryId] FOREIGN KEY ([InterviewCategoryId]) REFERENCES [InterviewCategories] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110154028_AddInterviewSessionsAndResponses'
)
BEGIN
    CREATE TABLE [InterviewResponses] (
        [Id] int NOT NULL IDENTITY,
        [InterviewSessionId] int NOT NULL,
        [InterviewQuestionId] int NOT NULL,
        [AnswerText] nvarchar(max) NOT NULL,
        [SubmittedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_InterviewResponses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InterviewResponses_InterviewQuestions_InterviewQuestionId] FOREIGN KEY ([InterviewQuestionId]) REFERENCES [InterviewQuestions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_InterviewResponses_InterviewSessions_InterviewSessionId] FOREIGN KEY ([InterviewSessionId]) REFERENCES [InterviewSessions] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110154028_AddInterviewSessionsAndResponses'
)
BEGIN
    CREATE INDEX [IX_InterviewResponses_InterviewQuestionId] ON [InterviewResponses] ([InterviewQuestionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110154028_AddInterviewSessionsAndResponses'
)
BEGIN
    CREATE INDEX [IX_InterviewResponses_InterviewSessionId] ON [InterviewResponses] ([InterviewSessionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110154028_AddInterviewSessionsAndResponses'
)
BEGIN
    CREATE INDEX [IX_InterviewSessions_InterviewCategoryId] ON [InterviewSessions] ([InterviewCategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110154028_AddInterviewSessionsAndResponses'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261110154028_AddInterviewSessionsAndResponses', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111071234_AddAspNetCoreIdentity'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261111071234_AddAspNetCoreIdentity', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111085408_AddInterviewSessionUserOwnership'
)
BEGIN
    ALTER TABLE [InterviewSessions] ADD [UserId] nvarchar(450) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111085408_AddInterviewSessionUserOwnership'
)
BEGIN

                    IF EXISTS (
                        SELECT 1
                        FROM dbo.InterviewSessions
                        WHERE UserId = N''
                    )
                    BEGIN
                        DECLARE @TestUserId nvarchar(450);

                        SELECT TOP (1)
                            @TestUserId = Id
                        FROM dbo.AspNetUsers
                        WHERE NormalizedEmail =
                            N'TESTUSER1@EXAMPLE.COM';

                        IF @TestUserId IS NULL
                        BEGIN
                            THROW 50001,
                                'Test user not found. Cannot migrate legacy sessions.',
                                1;
                        END;

                        UPDATE dbo.InterviewSessions
                        SET UserId = @TestUserId
                        WHERE UserId = N'';
                    END;

END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111085408_AddInterviewSessionUserOwnership'
)
BEGIN
    CREATE INDEX [IX_InterviewSessions_UserId] ON [InterviewSessions] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111085408_AddInterviewSessionUserOwnership'
)
BEGIN
    ALTER TABLE [InterviewSessions] ADD CONSTRAINT [FK_InterviewSessions_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111085408_AddInterviewSessionUserOwnership'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261111085408_AddInterviewSessionUserOwnership', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111192006_AddInterviewAssessments'
)
BEGIN
    CREATE TABLE [InterviewAssessments] (
        [Id] int NOT NULL IDENTITY,
        [InterviewResponseId] int NOT NULL,
        [Score] int NOT NULL,
        [Strengths] nvarchar(2000) NOT NULL,
        [AreasForImprovement] nvarchar(2000) NOT NULL,
        [ImprovementGuidance] nvarchar(2000) NOT NULL,
        [AssessmentMethod] nvarchar(50) NOT NULL,
        [AssessedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_InterviewAssessments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InterviewAssessments_InterviewResponses_InterviewResponseId] FOREIGN KEY ([InterviewResponseId]) REFERENCES [InterviewResponses] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111192006_AddInterviewAssessments'
)
BEGIN
    CREATE UNIQUE INDEX [IX_InterviewAssessments_InterviewResponseId] ON [InterviewAssessments] ([InterviewResponseId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111192006_AddInterviewAssessments'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261111192006_AddInterviewAssessments', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111193434_AddInterviewQuestionRubrics'
)
BEGIN
    CREATE TABLE [InterviewQuestionRubrics] (
        [Id] int NOT NULL IDENTITY,
        [InterviewQuestionId] int NOT NULL,
        [ExpectedConcepts] nvarchar(2000) NOT NULL,
        [AcceptableAlternatives] nvarchar(2000) NOT NULL,
        [AssessmentGuidance] nvarchar(2000) NOT NULL,
        [TechnicalAccuracyMarks] int NOT NULL,
        [KeyConceptMarks] int NOT NULL,
        [ClarityMarks] int NOT NULL,
        [PracticalExampleMarks] int NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_InterviewQuestionRubrics] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InterviewQuestionRubrics_InterviewQuestions_InterviewQuestionId] FOREIGN KEY ([InterviewQuestionId]) REFERENCES [InterviewQuestions] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111193434_AddInterviewQuestionRubrics'
)
BEGIN
    CREATE UNIQUE INDEX [IX_InterviewQuestionRubrics_InterviewQuestionId] ON [InterviewQuestionRubrics] ([InterviewQuestionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111193434_AddInterviewQuestionRubrics'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261111193434_AddInterviewQuestionRubrics', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112124941_AddInterviewSessionTimer'
)
BEGIN
    ALTER TABLE [InterviewSessions] ADD [ActiveDurationSeconds] bigint NOT NULL DEFAULT CAST(0 AS bigint);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112124941_AddInterviewSessionTimer'
)
BEGIN
    ALTER TABLE [InterviewSessions] ADD [IsTimerRunning] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112124941_AddInterviewSessionTimer'
)
BEGIN
    ALTER TABLE [InterviewSessions] ADD [LastTimerHeartbeatUtc] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112124941_AddInterviewSessionTimer'
)
BEGIN
    ALTER TABLE [InterviewSessions] ADD [TimerStartedAtUtc] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112124941_AddInterviewSessionTimer'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261112124941_AddInterviewSessionTimer', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112133312_AddInterviewSessionRowVersion'
)
BEGIN
    ALTER TABLE [InterviewSessions] ADD [RowVersion] rowversion NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112133312_AddInterviewSessionRowVersion'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261112133312_AddInterviewSessionRowVersion', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113093506_AddInterviewSessionQuestionSnapshots'
)
BEGIN
    CREATE TABLE [InterviewSessionQuestions] (
        [Id] int NOT NULL IDENTITY,
        [InterviewSessionId] int NOT NULL,
        [InterviewQuestionId] int NOT NULL,
        [QuestionText] nvarchar(1000) NOT NULL,
        [SuggestedAnswer] nvarchar(2000) NULL,
        [DifficultyLevel] nvarchar(30) NOT NULL,
        [DisplayOrder] int NOT NULL,
        [AssignedAtUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_InterviewSessionQuestions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InterviewSessionQuestions_InterviewQuestions_InterviewQuestionId] FOREIGN KEY ([InterviewQuestionId]) REFERENCES [InterviewQuestions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_InterviewSessionQuestions_InterviewSessions_InterviewSessionId] FOREIGN KEY ([InterviewSessionId]) REFERENCES [InterviewSessions] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113093506_AddInterviewSessionQuestionSnapshots'
)
BEGIN
    CREATE INDEX [IX_InterviewSessionQuestions_InterviewQuestionId] ON [InterviewSessionQuestions] ([InterviewQuestionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113093506_AddInterviewSessionQuestionSnapshots'
)
BEGIN
    CREATE UNIQUE INDEX [IX_InterviewSessionQuestions_InterviewSessionId_DisplayOrder] ON [InterviewSessionQuestions] ([InterviewSessionId], [DisplayOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113093506_AddInterviewSessionQuestionSnapshots'
)
BEGIN
    CREATE UNIQUE INDEX [IX_InterviewSessionQuestions_InterviewSessionId_InterviewQuestionId] ON [InterviewSessionQuestions] ([InterviewSessionId], [InterviewQuestionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113093506_AddInterviewSessionQuestionSnapshots'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261113093506_AddInterviewSessionQuestionSnapshots', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113162444_AddHybridAssessmentWorkflow'
)
BEGIN
    ALTER TABLE [InterviewAssessments] ADD [AssessmentStatus] nvarchar(50) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113162444_AddHybridAssessmentWorkflow'
)
BEGIN
    ALTER TABLE [InterviewAssessments] ADD [ProvisionalScore] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113162444_AddHybridAssessmentWorkflow'
)
BEGIN
    ALTER TABLE [InterviewAssessments] ADD [ReviewedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113162444_AddHybridAssessmentWorkflow'
)
BEGIN
    ALTER TABLE [InterviewAssessments] ADD [ReviewedByUserId] nvarchar(450) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261113162444_AddHybridAssessmentWorkflow'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261113162444_AddHybridAssessmentWorkflow', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261114095153_AddInterviewMisconceptionRules'
)
BEGIN
    CREATE TABLE [InterviewMisconceptionRules] (
        [Id] int NOT NULL IDENTITY,
        [InterviewQuestionId] int NOT NULL,
        [TriggerPhrase] nvarchar(500) NOT NULL,
        [FeedbackMessage] nvarchar(2000) NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_InterviewMisconceptionRules] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_InterviewMisconceptionRules_InterviewQuestions_InterviewQuestionId] FOREIGN KEY ([InterviewQuestionId]) REFERENCES [InterviewQuestions] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261114095153_AddInterviewMisconceptionRules'
)
BEGIN
    CREATE INDEX [IX_InterviewMisconceptionRules_InterviewQuestionId_IsActive] ON [InterviewMisconceptionRules] ([InterviewQuestionId], [IsActive]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261114095153_AddInterviewMisconceptionRules'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261114095153_AddInterviewMisconceptionRules', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261114102858_AddCandidateGuidanceToRubrics'
)
BEGIN
    ALTER TABLE [InterviewQuestionRubrics] ADD [CandidateGuidance] nvarchar(2000) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261114102858_AddCandidateGuidanceToRubrics'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261114102858_AddCandidateGuidanceToRubrics', N'8.0.22');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201122955_AddWebsiteActivityAndSuggestions'
)
BEGIN
    CREATE TABLE [UserSuggestions] (
        [Id] int NOT NULL IDENTITY,
        [Message] nvarchar(2000) NOT NULL,
        [UserId] nvarchar(450) NULL,
        [SubmittedUtc] datetime2 NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        CONSTRAINT [PK_UserSuggestions] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201122955_AddWebsiteActivityAndSuggestions'
)
BEGIN
    CREATE TABLE [WebsiteActivities] (
        [Id] bigint NOT NULL IDENTITY,
        [VisitorId] nvarchar(80) NOT NULL,
        [UserId] nvarchar(450) NULL,
        [ActivityType] nvarchar(30) NOT NULL,
        [PagePath] nvarchar(300) NOT NULL,
        [OccurredUtc] datetime2 NOT NULL,
        CONSTRAINT [PK_WebsiteActivities] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201122955_AddWebsiteActivityAndSuggestions'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261201122955_AddWebsiteActivityAndSuggestions', N'8.0.22');
END;
GO

COMMIT;
GO
