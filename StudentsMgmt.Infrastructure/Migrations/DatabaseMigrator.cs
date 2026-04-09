using Npgsql;

namespace StudentsMgmt.Infrastructure.Migrations;

public class DatabaseMigrator
{
    private readonly string _connectionString;

    public DatabaseMigrator(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void MigrateUp()
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        string script = @"CREATE TABLE IF NOT EXISTS Students(
            Uuid UUID PRIMARY KEY,
            Data JSONB NOT NULL
        );";

        using var command = new NpgsqlCommand(script, connection);
        command.ExecuteNonQuery();

        Console.WriteLine("Table added to database schema successfully.");
    }

    public void MigrateDown()
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        string script = @"DROP TABLE Students;";

        using var command = new NpgsqlCommand(script, connection);
        command.ExecuteNonQuery();

        Console.WriteLine("Table dropped to database schema successfully.");
    }
}