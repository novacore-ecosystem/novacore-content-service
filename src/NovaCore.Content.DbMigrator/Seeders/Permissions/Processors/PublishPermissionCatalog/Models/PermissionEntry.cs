namespace NovaCore.Content.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog.Models;

public sealed record PermissionEntry(
    string Key,
    string Group,
    string[] Providers);
