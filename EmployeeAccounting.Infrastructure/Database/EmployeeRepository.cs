using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Models;
using EmployeeAccounting.Domain.Entities;
using Npgsql;

namespace EmployeeAccounting.Infrastructure.Database;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly string _connectionString;

    public EmployeeRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Employee>> GetFilteredAsync(
        EmployeeSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();

        command.CommandText =
            """
            SELECT
                e.id,
                e.name,
                e.surname,
                e.middle_name,
                e.birth_date,
                e.birth_place_id,
                c.name,
                e.post_id,
                p.name,
                e.department_id,
                d.name,
                e.salary,
                e.is_dismissed
            FROM employees e
            JOIN cities c ON e.birth_place_id = c.id
            LEFT JOIN posts p ON e.post_id = p.id
            LEFT JOIN departments d ON e.department_id = d.id
            WHERE 1=1
            """;

        if (!string.IsNullOrWhiteSpace(criteria.FullName))
        {
            command.CommandText += """
                 AND (
                    e.surname ILIKE @search
                    OR e.name ILIKE @search
                    OR e.middle_name ILIKE @search
                    OR (e.surname || ' ' || e.name || ' ' || e.middle_name) ILIKE @search
                 )
                """;
            command.Parameters.AddWithValue("search", "%" + criteria.FullName.Trim() + "%");
        }

        if (criteria.BirthDateFrom != null)
        {
            command.CommandText += " AND e.birth_date >= @birthFrom";
            command.Parameters.Add("birthFrom", NpgsqlTypes.NpgsqlDbType.Date).Value = criteria.BirthDateFrom.Value.Date;
        }

        if (criteria.BirthDateTo != null)
        {
            command.CommandText += " AND e.birth_date <= @birthTo";
            command.Parameters.Add("birthTo", NpgsqlTypes.NpgsqlDbType.Date).Value = criteria.BirthDateTo.Value.Date;
        }

        if (criteria.DepartmentId is > 0)
        {
            command.CommandText += " AND e.department_id = @departmentId";
            command.Parameters.AddWithValue("departmentId", criteria.DepartmentId.Value);
        }

        if (criteria.PostId is > 0)
        {
            command.CommandText += " AND e.post_id = @postId";
            command.Parameters.AddWithValue("postId", criteria.PostId.Value);
        }

        if (!criteria.IncludeDismissed)
        {
            command.CommandText += " AND e.is_dismissed = FALSE";
        }

        command.CommandText += " ORDER BY e.surname, e.name, e.middle_name";

        var employees = new List<Employee>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            employees.Add(ReadListItem(reader));
        }

        return employees;
    }

    public async Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            SELECT
                e.id,
                e.name,
                e.surname,
                e.middle_name,
                e.birth_date,
                e.birth_place_id,
                c.name,
                e.phone,
                e.email,
                e.current_address,
                e.post_id,
                p.name,
                p.description,
                e.department_id,
                d.name,
                e.salary,
                e.etc_information,
                e.photo,
                e.is_dismissed
            FROM employees e
            JOIN cities c ON e.birth_place_id = c.id
            LEFT JOIN posts p ON e.post_id = p.id
            LEFT JOIN departments d ON e.department_id = d.id
            WHERE e.id = @id
            """,
            connection);
        command.Parameters.AddWithValue("id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return ReadDetails(reader);
    }

    public async Task<int> CreateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            INSERT INTO employees (
                name, surname, middle_name, birth_date, birth_place_id,
                phone, email, current_address, post_id, department_id,
                salary, etc_information, photo, is_dismissed)
            VALUES (
                @name, @surname, @middleName, @birthDate, @birthPlaceId,
                @phone, @email, @currentAddress, @postId, @departmentId,
                @salary, @etcInformation, @photo, @isDismissed)
            RETURNING id
            """,
            connection);
        AddEmployeeParameters(command, employee);
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    public async Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            UPDATE employees SET
                name = @name,
                surname = @surname,
                middle_name = @middleName,
                birth_date = @birthDate,
                birth_place_id = @birthPlaceId,
                phone = @phone,
                email = @email,
                current_address = @currentAddress,
                post_id = @postId,
                department_id = @departmentId,
                salary = @salary,
                etc_information = @etcInformation,
                photo = @photo,
                is_dismissed = @isDismissed
            WHERE id = @id
            """,
            connection);
        AddEmployeeParameters(command, employee);
        command.Parameters.AddWithValue("id", employee.Id ?? 0);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand("DELETE FROM employees WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", id);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DismissAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            "UPDATE employees SET is_dismissed = TRUE WHERE id = @id",
            connection);
        command.Parameters.AddWithValue("id", id);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static void AddEmployeeParameters(NpgsqlCommand command, Employee employee)
    {
        command.Parameters.AddWithValue("name", employee.Name);
        command.Parameters.AddWithValue("surname", employee.Surname);
        command.Parameters.AddWithValue("middleName", employee.MiddleName);
        command.Parameters.Add("birthDate", NpgsqlTypes.NpgsqlDbType.Date).Value = employee.BirthDate.Date;
        command.Parameters.AddWithValue("birthPlaceId", employee.BirthPlaceId);
        command.Parameters.AddWithValue("phone", DbValue(employee.Phone));
        command.Parameters.AddWithValue("email", DbValue(employee.Email));
        command.Parameters.AddWithValue("currentAddress", DbValue(employee.CurrentAddress));
        command.Parameters.AddWithValue("postId", employee.PostId is > 0 ? employee.PostId.Value : DBNull.Value);
        command.Parameters.AddWithValue("departmentId", employee.DepartmentId is > 0 ? employee.DepartmentId.Value : DBNull.Value);
        command.Parameters.AddWithValue("salary", employee.Salary);
        command.Parameters.AddWithValue("etcInformation", (object?)employee.EtcInformation ?? DBNull.Value);
        command.Parameters.AddWithValue("photo", (object?)employee.Photo ?? DBNull.Value);
        command.Parameters.AddWithValue("isDismissed", employee.IsDismissed);
    }

    private static Employee ReadListItem(NpgsqlDataReader reader)
    {
        var birthPlaceId = reader.GetInt32(5);
        int? postId = reader.IsDBNull(7) ? null : reader.GetInt32(7);
        int? departmentId = reader.IsDBNull(9) ? null : reader.GetInt32(9);

        return new Employee
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Surname = reader.GetString(2),
            MiddleName = reader.GetString(3),
            BirthDate = reader.GetDateTime(4),
            BirthPlaceId = birthPlaceId,
            BirthPlace = new City(birthPlaceId, reader.GetString(6), string.Empty),
            PostId = postId,
            Post = postId is > 0 ? new Post(postId.Value, ReadText(reader, 8), string.Empty) : null,
            DepartmentId = departmentId,
            Department = departmentId is > 0 ? new Department(departmentId.Value, ReadText(reader, 10)) : null,
            Salary = reader.GetDecimal(11),
            IsDismissed = reader.GetBoolean(12)
        };
    }

    private static Employee ReadDetails(NpgsqlDataReader reader)
    {
        var birthPlaceId = reader.GetInt32(5);
        int? postId = reader.IsDBNull(10) ? null : reader.GetInt32(10);
        int? departmentId = reader.IsDBNull(13) ? null : reader.GetInt32(13);

        return new Employee
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Surname = reader.GetString(2),
            MiddleName = reader.GetString(3),
            BirthDate = reader.GetDateTime(4),
            BirthPlaceId = birthPlaceId,
            BirthPlace = new City(birthPlaceId, reader.GetString(6), string.Empty),
            Phone = ReadText(reader, 7),
            Email = ReadText(reader, 8),
            CurrentAddress = ReadText(reader, 9),
            PostId = postId,
            Post = postId is > 0 ? new Post(postId.Value, ReadText(reader, 11), ReadText(reader, 12)) : null,
            DepartmentId = departmentId,
            Department = departmentId is > 0 ? new Department(departmentId.Value, ReadText(reader, 14)) : null,
            Salary = reader.GetDecimal(15),
            EtcInformation = reader.IsDBNull(16) ? null : reader.GetString(16),
            Photo = reader.IsDBNull(17) ? null : (byte[])reader[17],
            IsDismissed = reader.GetBoolean(18)
        };
    }

    private static object DbValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
    }

    private static string ReadText(NpgsqlDataReader reader, int ordinal)
    {
        return reader.IsDBNull(ordinal) ? string.Empty : reader.GetString(ordinal);
    }
}
