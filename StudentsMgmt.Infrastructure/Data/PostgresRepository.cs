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
            "INSERT INTO Students (Id, Data) VALUES (@id, @data::jsonb)", connection
        );
        command.Parameters.AddWithValue("id", student.Id);
        command.Parameters.AddWithValue("data", studentJson);
        command.ExecuteNonQuery();
    }

    void IStudentRepository.Delete(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        using var command = new NpgsqlCommand(
            "DELETE FROM Students WHERE Id = @id", connection
        );
        command.Parameters.AddWithValue("id", id);
        command.ExecuteNonQuery();
    }

    IEnumerable<Student> IStudentRepository.GetAll()
    {
        var students = new List<Student>();
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        using var command = new NpgsqlCommand(
            "SELECT Data FROM Students", connection
        );
        using var read = command.ExecuteReader();
        while (read.Read())
        {
            var student = JsonSerializer.Deserialize<Student>(read.GetString(0));
            if (student != null)
                students.Add(student);
        }
        return students;
    }

    Student? IStudentRepository.GetById(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();

        using var command = new NpgsqlCommand(
            "SELECT Data FROM Students where Id = @id", connection
        );
        command.Parameters.AddWithValue("id", id);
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