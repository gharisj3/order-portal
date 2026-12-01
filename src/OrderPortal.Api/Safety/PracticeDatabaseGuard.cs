using System.Data.Common;

namespace OrderPortal.Api.Safety;

public static class PracticeDatabaseGuard
{
    public const string RequiredPrefix = "OrderPortal_Training_";

    public static void EnsurePracticeDatabase(string? connectionString)
    {
        var databaseName = GetDatabaseName(connectionString);

        if (string.IsNullOrWhiteSpace(databaseName))
        {
            throw new InvalidOperationException(
                "Practice database check failed: no database name was found.");
        }

        if (!databaseName.StartsWith(RequiredPrefix, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"Practice database check failed: database name must start with '{RequiredPrefix}'.");
        }
    }

    private static string? GetDatabaseName(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return null;
        }

        var builder = new DbConnectionStringBuilder { ConnectionString = connectionString };

        return builder.TryGetValue("Database", out var value) ? value as string : null;
    }
}
