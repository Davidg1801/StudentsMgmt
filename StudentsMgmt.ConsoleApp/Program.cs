using StudentsMgmt.Core.Services;
using StudentsMgmt.Infrastructure.Data;
using StudentsMgmt.Core.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;
using StudentsMgmt.Infrastructure.Migrations;
namespace StudentsMgmt.ConsoleApp;

public class Program
{
    static void Main(string[] args)
    {
        DotNetEnv.Env.Load();
        string host = "localhost";
        string user = Environment.GetEnvironmentVariable("DB_USER") ?? "postgres";
        string pass = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "";
        string db = Environment.GetEnvironmentVariable("DB_NAME") ?? "postgres";
        string port = Environment.GetEnvironmentVariable("DB_PORT") ?? "5432";

        string _connectionString = $"Host={host};Port={port};Username={user};Password={pass};Database={db}";


        var migrator = new DatabaseMigrator(_connectionString);
        migrator.MigrateUp();

        IStudentRepository repo = new PostgresRepository(_connectionString);
        //IStudentRepository repo = new InMemoryRepository();
        StudentService service = new StudentService(repo);
        ConsoleInterface ui = new ConsoleInterface(service);

        ui.Run();
    }
}
