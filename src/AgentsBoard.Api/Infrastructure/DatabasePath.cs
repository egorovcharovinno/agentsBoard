using Microsoft.Data.Sqlite;

namespace AgentsBoard.Api.Infrastructure;

public static class DatabasePath
{
    // SQLite resolves a relative Data Source against the process working directory. Anchoring it to the
    // content root keeps one database file no matter which folder the API is started from.
    public static string AnchorToContentRoot(string connectionString, string contentRootPath, out string databaseFile)
    {
        var builder = new SqliteConnectionStringBuilder(connectionString);
        databaseFile = Path.GetFullPath(builder.DataSource, contentRootPath);
        Directory.CreateDirectory(Path.GetDirectoryName(databaseFile) ?? contentRootPath);
        builder.DataSource = databaseFile;
        return builder.ToString();
    }
}
