using DotNetEnv;
using StudentsMgmt.Core.Services;
using StudentsMgmt.Core.Interfaces;
using StudentsMgmt.Infrastructure.Migrations;
using StudentsMgmt.Infrastructure.Data;
using Scalar.AspNetCore;
using Sprache;
using StudentsMgmt.Api.DTOs;
using StudentsMgmt.Auth.Basic;
using StudentsMgmt.Auth.Contracts;
using StudentsMgmt.Api.Services;
using StudentsMgmt.Auth.Jwt;

namespace StudentsMgmt.Api;

public class Program
{
    public static void Main(string[] args)
    {
        Env.Load();
        var builder = WebApplication.CreateBuilder(args);
        string host = "localhost";
        string user = Environment.GetEnvironmentVariable("DB_USER") ?? "postgres";
        string pass = Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "";
        string db = Environment.GetEnvironmentVariable("DB_NAME") ?? "postgres";
        string port = Environment.GetEnvironmentVariable("DB_PORT") ?? "5432";

        string _connectionString = $"Host={host};Port={port};Username={user};Password={pass};Database={db}";

        var migrator = new DatabaseMigrator(_connectionString);
        migrator.MigrateUp();

        builder.Services.AddScoped<IStudentRepository>(provider => new PostgresRepository(_connectionString));
        builder.Services.AddScoped<StudentService>();
        builder.Services.AddScoped<IAuthorization, AuthService>();
        //IStudentRepository repo = new PostgresRepository(_connectionString);
        //StudentService service = new StudentService(repo);

        // Add services to the container.
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();


        app.MapGet("/api/students", (StudentService service) =>
        {
            var students = service.GetAllStudents();
            var response = students.Select(s => new StudentResponse(s.Uuid, s.Name));
            return TypedResults.Ok(response);
        })
        .AddEndpointFilter<JwtAuthorizationFilter>();

        app.MapPost("/api/students", IResult (CreateStudentRequest request, StudentService service) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return TypedResults.BadRequest("Name is required");
            //return Results.BadRequest("Name is required");

            service.AddStudent(request.Name);
            return TypedResults.Created("/api/students", request);
        })
        .Produces<CreateStudentRequest>(StatusCodes.Status201Created)
        .Produces<string>(StatusCodes.Status400BadRequest);

        app.MapDelete("/api/students/{uuid:guid}", IResult (Guid uuid, StudentService service) =>
        {
            service.DeleteStudent(uuid);

            return Results.NoContent();
        })
        .Produces(StatusCodes.Status204NoContent)
        .AddEndpointFilter<BasicAuthorizationFilter>();
        app.Run();
    }
}


