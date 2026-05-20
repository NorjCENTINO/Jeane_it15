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

CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [AuditLogs] (
    [Id] int NOT NULL IDENTITY,
    [BranchId] int NULL,
    [UserId] nvarchar(max) NOT NULL,
    [Action] nvarchar(max) NOT NULL,
    [Module] nvarchar(max) NOT NULL,
    [EntityName] nvarchar(max) NOT NULL,
    [EntityId] nvarchar(max) NOT NULL,
    [Timestamp] datetime2 NOT NULL,
    [Details] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Branches] (
    [Id] int NOT NULL IDENTITY,
    [BranchName] nvarchar(max) NOT NULL,
    [Location] nvarchar(max) NULL,
    [ContactNumber] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Branches] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AccountRequests] (
    [Id] int NOT NULL IDENTITY,
    [BranchId] int NULL,
    [Email] nvarchar(max) NOT NULL,
    [FullName] nvarchar(100) NOT NULL,
    [RequestedRole] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [DateRequested] datetime2 NOT NULL,
    CONSTRAINT [PK_AccountRequests] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AccountRequests_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([Id])
);
GO

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [FullName] nvarchar(max) NULL,
    [BranchId] int NULL,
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
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUsers_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([Id])
);
GO

CREATE TABLE [Budgets] (
    [Id] int NOT NULL IDENTITY,
    [BranchId] int NOT NULL,
    [CategoryName] nvarchar(max) NOT NULL,
    [MonthlyLimit] decimal(10,2) NOT NULL,
    [CurrentSpending] decimal(10,2) NOT NULL,
    CONSTRAINT [PK_Budgets] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Budgets_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Inventories] (
    [Id] int NOT NULL IDENTITY,
    [BranchId] int NOT NULL,
    [ItemName] nvarchar(max) NOT NULL,
    [Quantity] int NOT NULL,
    CONSTRAINT [PK_Inventories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Inventories_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [InventoryTransactions] (
    [Id] int NOT NULL IDENTITY,
    [BranchId] int NOT NULL,
    [ItemName] nvarchar(max) NOT NULL,
    [TransactionType] nvarchar(max) NOT NULL,
    [Quantity] int NOT NULL,
    [PreviousStock] int NOT NULL,
    [NewStock] int NOT NULL,
    [Reason] nvarchar(max) NULL,
    [PerformedBy] nvarchar(max) NOT NULL,
    [TransactionDate] datetime2 NOT NULL,
    [IsArchived] bit NOT NULL,
    [ArchivedDate] datetime2 NULL,
    CONSTRAINT [PK_InventoryTransactions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_InventoryTransactions_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(128) NOT NULL,
    [ProviderKey] nvarchar(128) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(128) NOT NULL,
    [Name] nvarchar(128) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ResourceRequests] (
    [Id] int NOT NULL IDENTITY,
    [BranchId] int NOT NULL,
    [UserId] nvarchar(450) NOT NULL,
    [ForwardedByUserId] nvarchar(450) NULL,
    [HasPurchaseOrder] bit NOT NULL,
    [TotalAmount] decimal(18,2) NULL,
    [Category] nvarchar(max) NULL,
    [EstimatedAmount] decimal(10,2) NULL,
    [Supplier] nvarchar(max) NULL,
    [ReceivedQuantity] int NULL,
    [ItemName] nvarchar(max) NOT NULL,
    [Quantity] int NOT NULL,
    [Purpose] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [RequestDate] datetime2 NOT NULL,
    [DecisionDate] datetime2 NULL,
    [IsArchived] bit NOT NULL,
    [ArchivedDate] datetime2 NULL,
    CONSTRAINT [PK_ResourceRequests] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ResourceRequests_AspNetUsers_ForwardedByUserId] FOREIGN KEY ([ForwardedByUserId]) REFERENCES [AspNetUsers] ([Id]),
    CONSTRAINT [FK_ResourceRequests_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ResourceRequests_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Invoices] (
    [Id] int NOT NULL IDENTITY,
    [BranchId] int NOT NULL,
    [ResourceRequestId] int NOT NULL,
    [Supplier] nvarchar(max) NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [PaymentStatus] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [PaidDate] datetime2 NULL,
    [DueDate] datetime2 NULL,
    [InvoiceNumber] nvarchar(max) NOT NULL,
    [Notes] nvarchar(max) NULL,
    [AttachmentPath] nvarchar(max) NULL,
    [AmountPaid] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Invoices] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Invoices_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([Id]),
    CONSTRAINT [FK_Invoices_ResourceRequests_ResourceRequestId] FOREIGN KEY ([ResourceRequestId]) REFERENCES [ResourceRequests] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_AccountRequests_BranchId] ON [AccountRequests] ([BranchId]);
GO

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
GO

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
GO

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
GO

CREATE INDEX [IX_AspNetUsers_BranchId] ON [AspNetUsers] ([BranchId]);
GO

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO

CREATE INDEX [IX_Budgets_BranchId] ON [Budgets] ([BranchId]);
GO

CREATE INDEX [IX_Inventories_BranchId] ON [Inventories] ([BranchId]);
GO

CREATE INDEX [IX_InventoryTransactions_BranchId] ON [InventoryTransactions] ([BranchId]);
GO

CREATE INDEX [IX_Invoices_BranchId] ON [Invoices] ([BranchId]);
GO

CREATE INDEX [IX_Invoices_ResourceRequestId] ON [Invoices] ([ResourceRequestId]);
GO

CREATE INDEX [IX_ResourceRequests_BranchId] ON [ResourceRequests] ([BranchId]);
GO

CREATE INDEX [IX_ResourceRequests_ForwardedByUserId] ON [ResourceRequests] ([ForwardedByUserId]);
GO

CREATE INDEX [IX_ResourceRequests_UserId] ON [ResourceRequests] ([UserId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260404164538_InitialCreate_Final', N'8.0.13');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [BarangayPolicies] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Category] nvarchar(max) NOT NULL,
    [EffectiveDate] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModified] datetime2 NULL,
    [BranchId] int NULL,
    CONSTRAINT [PK_BarangayPolicies] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_BarangayPolicies_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([Id])
);
GO

CREATE TABLE [ComplianceRecords] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [NextAuditDate] datetime2 NOT NULL,
    [LastUpdated] datetime2 NOT NULL,
    [BranchId] int NULL,
    CONSTRAINT [PK_ComplianceRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ComplianceRecords_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([Id])
);
GO

CREATE TABLE [IncidentReports] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Location] nvarchar(max) NOT NULL,
    [IncidentDate] datetime2 NOT NULL,
    [Severity] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [ReportedDate] datetime2 NOT NULL,
    [ReportedBy] nvarchar(max) NULL,
    [BranchId] int NULL,
    CONSTRAINT [PK_IncidentReports] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_IncidentReports_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([Id])
);
GO

CREATE TABLE [RiskRecords] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Level] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [LastAssessment] datetime2 NOT NULL,
    [NextAssessment] datetime2 NULL,
    [MitigationPlan] nvarchar(max) NOT NULL,
    [BranchId] int NULL,
    CONSTRAINT [PK_RiskRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RiskRecords_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([Id])
);
GO

CREATE INDEX [IX_BarangayPolicies_BranchId] ON [BarangayPolicies] ([BranchId]);
GO

CREATE INDEX [IX_ComplianceRecords_BranchId] ON [ComplianceRecords] ([BranchId]);
GO

CREATE INDEX [IX_IncidentReports_BranchId] ON [IncidentReports] ([BranchId]);
GO

CREATE INDEX [IX_RiskRecords_BranchId] ON [RiskRecords] ([BranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260427161405_AddChairmanPortalTables', N'8.0.13');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP TABLE [Budgets];
GO

DROP TABLE [Inventories];
GO

DROP TABLE [InventoryTransactions];
GO

DROP TABLE [Invoices];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260501102201_RemoveUnusedModules_Final', N'8.0.13');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DROP TABLE [ResourceRequests];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260501112232_RemoveProcurementModule_Final', N'8.0.13');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [RiskRecords] ADD [Category] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [RiskRecords] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [RiskRecords] ADD [CreatedBy] nvarchar(max) NULL;
GO

ALTER TABLE [RiskRecords] ADD [DateIdentified] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [RiskRecords] ADD [Impact] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [RiskRecords] ADD [Likelihood] int NOT NULL DEFAULT 0;
GO

ALTER TABLE [RiskRecords] ADD [Location] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [RiskRecords] ADD [UpdatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [IncidentReports] ADD [ActionTaken] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [IncidentReports] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [IncidentReports] ADD [DateReported] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [IncidentReports] ADD [IncidentType] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [IncidentReports] ADD [PriorityLevel] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [IncidentReports] ADD [UpdatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [ComplianceRecords] ADD [AssignedTo] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [ComplianceRecords] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [ComplianceRecords] ADD [CreatedBy] nvarchar(max) NULL;
GO

ALTER TABLE [ComplianceRecords] ADD [DueDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [ComplianceRecords] ADD [Remarks] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [ComplianceRecords] ADD [RequirementType] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [ComplianceRecords] ADD [UpdatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [BarangayPolicies] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [BarangayPolicies] ADD [CreatedBy] nvarchar(max) NULL;
GO

ALTER TABLE [BarangayPolicies] ADD [Status] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [BarangayPolicies] ADD [UpdatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

CREATE TABLE [ReportRecords] (
    [Id] int NOT NULL IDENTITY,
    [ReportType] nvarchar(max) NOT NULL,
    [ReportTitle] nvarchar(max) NOT NULL,
    [GeneratedBy] nvarchar(max) NOT NULL,
    [DateGenerated] datetime2 NOT NULL,
    [FiltersUsed] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NOT NULL,
    [BranchId] int NULL,
    CONSTRAINT [PK_ReportRecords] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ReportRecords_Branches_BranchId] FOREIGN KEY ([BranchId]) REFERENCES [Branches] ([Id])
);
GO

CREATE INDEX [IX_ReportRecords_BranchId] ON [ReportRecords] ([BranchId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260501114035_ApplyModuleSpecs', N'8.0.13');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RiskRecords]') AND [c].[name] = N'LastAssessment');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [RiskRecords] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [RiskRecords] DROP COLUMN [LastAssessment];
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RiskRecords]') AND [c].[name] = N'MitigationPlan');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [RiskRecords] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [RiskRecords] DROP COLUMN [MitigationPlan];
GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[RiskRecords]') AND [c].[name] = N'NextAssessment');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [RiskRecords] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [RiskRecords] DROP COLUMN [NextAssessment];
GO

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[IncidentReports]') AND [c].[name] = N'IncidentDate');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [IncidentReports] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [IncidentReports] DROP COLUMN [IncidentDate];
GO

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[IncidentReports]') AND [c].[name] = N'ReportedDate');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [IncidentReports] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [IncidentReports] DROP COLUMN [ReportedDate];
GO

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[IncidentReports]') AND [c].[name] = N'Severity');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [IncidentReports] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [IncidentReports] DROP COLUMN [Severity];
GO

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ComplianceRecords]') AND [c].[name] = N'LastUpdated');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [ComplianceRecords] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [ComplianceRecords] DROP COLUMN [LastUpdated];
GO

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ComplianceRecords]') AND [c].[name] = N'NextAuditDate');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [ComplianceRecords] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [ComplianceRecords] DROP COLUMN [NextAuditDate];
GO

DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[BarangayPolicies]') AND [c].[name] = N'CreatedDate');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [BarangayPolicies] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [BarangayPolicies] DROP COLUMN [CreatedDate];
GO

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[BarangayPolicies]') AND [c].[name] = N'IsActive');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [BarangayPolicies] DROP CONSTRAINT [' + @var9 + '];');
ALTER TABLE [BarangayPolicies] DROP COLUMN [IsActive];
GO

DECLARE @var10 sysname;
SELECT @var10 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[BarangayPolicies]') AND [c].[name] = N'LastModified');
IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [BarangayPolicies] DROP CONSTRAINT [' + @var10 + '];');
ALTER TABLE [BarangayPolicies] DROP COLUMN [LastModified];
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260501121932_FinalSchemaCleanup', N'8.0.13');
GO

COMMIT;
GO

