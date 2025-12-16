using Microsoft.Data.Sqlite;

namespace Medhasya.Smriti.Api.IntegrationTest;

public static class SqliteConnectionExtensions
{
    public static void ExecuteAll(this SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}