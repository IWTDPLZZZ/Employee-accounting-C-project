using System.Text;
using EmployeeAccounting.Application.Interfaces;
using Npgsql;

namespace EmployeeAccounting.Infrastructure.Database;

public class DatabaseInitializer : IDatabaseInitializer
{
    private readonly string _serverConnectionString;
    private readonly string _defaultConnectionString;
    private readonly string _databaseName;

    public DatabaseInitializer(string serverConnectionString, string defaultConnectionString)
    {
        _serverConnectionString = serverConnectionString;
        _defaultConnectionString = defaultConnectionString;
        _databaseName = new NpgsqlConnectionStringBuilder(defaultConnectionString).Database
            ?? "employee_accounting";
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await EnsureDatabaseExistsAsync(cancellationToken);
        await EnsureTablesExistAsync(cancellationToken);
        await SeedAllDictionariesAsync(cancellationToken);
    }

    private async Task EnsureDatabaseExistsAsync(CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(_serverConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using (var check = new NpgsqlCommand("SELECT 1 FROM pg_database WHERE datname = @dbName", connection))
        {
            check.Parameters.AddWithValue("dbName", _databaseName);
            if (await check.ExecuteScalarAsync(cancellationToken) != null)
            {
                return;
            }
        }

        await using var create = new NpgsqlCommand($"CREATE DATABASE \"{_databaseName}\"", connection);
        await create.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task EnsureTablesExistAsync(CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(_defaultConnectionString);
        await connection.OpenAsync(cancellationToken);

        await using var cmd = new NpgsqlCommand(
            """
            CREATE TABLE IF NOT EXISTS departments (
                id SERIAL PRIMARY KEY,
                name TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS posts (
                id SERIAL PRIMARY KEY,
                name TEXT NOT NULL,
                description TEXT
            );

            CREATE TABLE IF NOT EXISTS cities (
                id SERIAL PRIMARY KEY,
                name TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS employees (
                id SERIAL PRIMARY KEY,
                name TEXT NOT NULL,
                surname TEXT NOT NULL,
                middle_name TEXT NOT NULL,
                birth_date DATE NOT NULL,
                birth_place_id INTEGER NOT NULL REFERENCES cities(id),
                phone TEXT,
                email TEXT,
                current_address TEXT,
                post_id INTEGER REFERENCES posts(id),
                department_id INTEGER REFERENCES departments(id),
                salary NUMERIC NOT NULL DEFAULT 0,
                etc_information TEXT,
                photo BYTEA,
                is_dismissed BOOLEAN NOT NULL DEFAULT FALSE
            );
            """,
            connection);
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task SeedAllDictionariesAsync(CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(_defaultConnectionString);
        await connection.OpenAsync(cancellationToken);

        await SeedDepartmentsAsync(connection, cancellationToken);
        await SeedPostsAsync(connection, cancellationToken);
        await SeedCitiesAsync(connection, cancellationToken);
    }

    private static async Task SeedDepartmentsAsync(NpgsqlConnection connection, CancellationToken cancellationToken)
    {
        if (!await IsTableEmptyAsync(connection, "departments", cancellationToken))
        {
            return;
        }

        foreach (var name in await ReadNonEmptyLinesAsync("department.csv", cancellationToken))
        {
            await using var cmd = new NpgsqlCommand("INSERT INTO departments (name) VALUES (@name)", connection);
            cmd.Parameters.AddWithValue("name", name);
            await cmd.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task SeedPostsAsync(NpgsqlConnection connection, CancellationToken cancellationToken)
    {
        if (!await IsTableEmptyAsync(connection, "posts", cancellationToken))
        {
            return;
        }

        foreach (var line in await ReadNonEmptyLinesAsync("post.csv", cancellationToken))
        {
            var parts = line.Split(';', 2);
            var name = parts[0].Trim();
            var description = parts.Length > 1 ? parts[1].Trim() : string.Empty;

            await using var cmd = new NpgsqlCommand(
                "INSERT INTO posts (name, description) VALUES (@name, @description)",
                connection);
            cmd.Parameters.AddWithValue("name", name);
            cmd.Parameters.AddWithValue("description", description);
            await cmd.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task SeedCitiesAsync(NpgsqlConnection connection, CancellationToken cancellationToken)
    {
        if (!await IsTableEmptyAsync(connection, "cities", cancellationToken))
        {
            return;
        }

        foreach (var name in await ReadNonEmptyLinesAsync("city.csv", cancellationToken))
        {
            await using var cmd = new NpgsqlCommand("INSERT INTO cities (name) VALUES (@name)", connection);
            cmd.Parameters.AddWithValue("name", name);
            await cmd.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static async Task<bool> IsTableEmptyAsync(
        NpgsqlConnection connection,
        string tableName,
        CancellationToken cancellationToken)
    {
        await using var cmd = new NpgsqlCommand($"SELECT COUNT(*) FROM {tableName}", connection);
        return Convert.ToInt64(await cmd.ExecuteScalarAsync(cancellationToken)) == 0;
    }

    private static async Task<string[]> ReadNonEmptyLinesAsync(string fileName, CancellationToken cancellationToken)
    {
        var lines = await File.ReadAllLinesAsync(ResolveCsvPath(fileName), Encoding.UTF8, cancellationToken);
        return lines
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToArray();
    }

    private static string ResolveCsvPath(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "csv", fileName);
        if (File.Exists(path))
        {
            return path;
        }

        throw new FileNotFoundException($"Не найден файл справочника: {fileName}", path);
    }
}
