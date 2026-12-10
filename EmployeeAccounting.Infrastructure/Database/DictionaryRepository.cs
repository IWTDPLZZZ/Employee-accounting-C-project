using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Domain.Entities;
using Npgsql;

namespace EmployeeAccounting.Infrastructure.Database;

public class DictionaryRepository : IDictionaryRepository
{
    private readonly string _connectionString;

    public DictionaryRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Department>> GetDepartmentsAsync(CancellationToken cancellationToken = default)
    {
        var departments = new List<Department>();
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand("SELECT id, name FROM departments ORDER BY id", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1);
            departments.Add(new Department(id, name));
        }
        return departments;
    }

    public async Task<List<Post>> GetPostsAsync(CancellationToken cancellationToken = default)
    {
        var posts = new List<Post>();
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand("SELECT id, name, description FROM posts ORDER BY id", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1);
            string description = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
            posts.Add(new Post(id, name, description));
        }
        return posts;
    }

    public async Task<List<City>> GetCitiesAsync(CancellationToken cancellationToken = default)
    {
        var cities = new List<City>();
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new NpgsqlCommand("SELECT id, name FROM cities ORDER BY id", connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            int id = reader.GetInt32(0);
            string name = reader.GetString(1);
            cities.Add(new City(id, name, string.Empty));
        }
        return cities;
    }
}
