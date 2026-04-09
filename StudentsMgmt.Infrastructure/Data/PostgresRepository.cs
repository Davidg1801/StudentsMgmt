using System.Text.Json;
using Npgsql;
using StudentsMgmt.Core.Entities;
using StudentsMgmt.Core.Interfaces;

namespace StudentsMgmt.Infrastructure.Data;

public class PostgresRepository : IStudentRepository
{
    private readonly string _connectionString;

    public PostgresRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    void IStudentRepository.Add(Student student)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        string studentJson = JsonSerializer.Serialize(student);

        using var command = new NpgsqlCommand(
            "INSERT INTO Students (Uuid, Data) VALUES (@uuid, @data::jsonb)", connection
        );
        command.Parameters.AddWithValue("uuid", student.Uuid);
        command.Parameters.AddWithValue("data", studentJson);
        command.ExecuteNonQuery();
    }

    void IStudentRepository.Delete(Guid uuid)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        using var command = new NpgsqlCommand(
            "DELETE FROM Students WHERE Uuid = @uuid", connection
        );
        command.Parameters.AddWithValue("uuid", uuid);
        command.ExecuteNonQuery();
    }

    IEnumerable<Student> IStudentRepository.GetAll()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var students = new List<Student>();
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        using var command = new NpgsqlCommand(
            "SELECT Data FROM Students", connection
        );
        using var read = command.ExecuteReader();
        while (read.Read())
        {
            var student = JsonSerializer.Deserialize<Student>(read.GetString(0), options);
            if (student != null)
                students.Add(student);
        }
        return students;
    }

    Student? IStudentRepository.GetById(Guid uuid)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        using var command = new NpgsqlCommand(
            "SELECT Data FROM Students where Uuid = @uuid", connection
        );
        command.Parameters.AddWithValue("uuid", uuid);
        using var read = command.ExecuteReader();
        if (read.Read())
        {
            var student = JsonSerializer.Deserialize<Student>(read.GetString(0));
            return student;
        }
        return null;
    }

    void IStudentRepository.Load()
    {

    }

    void IStudentRepository.Save()
    {

    }
}