namespace NovaCore.Content.DbMigrator.Seeders.Permissions.Processors.PublishPermissionCatalog.History;

public sealed record PermissionEntry(
    string Key,
    string Group,
    string[] Providers);
