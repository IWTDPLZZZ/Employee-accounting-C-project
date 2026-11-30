using EmployeeAccounting.Application.Interfaces;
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

    public List<Employee> GetFiltered(Employee filter)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        using var command = connection.CreateCommand();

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
            JOIN posts p ON e.post_id = p.id
            JOIN departments d ON e.department_id = d.id
            WHERE 1=1
            """;

        if (!string.IsNullOrWhiteSpace(filter.Surname))
        {
            command.CommandText += """
                 AND (
                    e.surname ILIKE @search
                    OR e.name ILIKE @search
                    OR e.middle_name ILIKE @search
                 )
                """;
            command.Parameters.AddWithValue("search", "%" + filter.Surname.Trim() + "%");
        }

        if (filter.DepartmentId > 0)
        {
            command.CommandText += " AND e.department_id = @departmentId";
            command.Parameters.AddWithValue("departmentId", filter.DepartmentId);
        }

        if (filter.PostId > 0)
        {
            command.CommandText += " AND e.post_id = @postId";
            command.Parameters.AddWithValue("postId", filter.PostId);
        }

        if (!filter.IsDismissed)
        {
            command.CommandText += " AND e.is_dismissed = FALSE";
        }

        command.CommandText += " ORDER BY e.surname, e.name, e.middle_name";

        var employees = new List<Employee>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            employees.Add(ReadListItem(reader));
        }

        return employees;
    }

    public Employee? GetById(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        using var command = new NpgsqlCommand(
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
            JOIN posts p ON e.post_id = p.id
            JOIN departments d ON e.department_id = d.id
            WHERE e.id = @id
            """,
            connection);
        command.Parameters.AddWithValue("id", id);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        return ReadDetails(reader);
    }

    public int Create(Employee employee)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        using var command = new NpgsqlCommand(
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
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public void Update(Employee employee)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        using var command = new NpgsqlCommand(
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
        command.Parameters.AddWithValue("id", employee.Id);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        using var command = new NpgsqlCommand("DELETE FROM employees WHERE id = @id", connection);
        command.Parameters.AddWithValue("id", id);
        command.ExecuteNonQuery();
    }

    public void Dismiss(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        connection.Open();
        using var command = new NpgsqlCommand(
            "UPDATE employees SET is_dismissed = TRUE WHERE id = @id",
            connection);
        command.Parameters.AddWithValue("id", id);
        command.ExecuteNonQuery();
    }

    private static void AddEmployeeParameters(NpgsqlCommand command, Employee employee)
    {
        command.Parameters.AddWithValue("name", employee.Name);
        command.Parameters.AddWithValue("surname", employee.Surname);
        command.Parameters.AddWithValue("middleName", employee.MiddleName);
        command.Parameters.AddWithValue("birthDate", employee.BirthDate);
        command.Parameters.AddWithValue("birthPlaceId", employee.BirthPlaceId);
        command.Parameters.AddWithValue("phone", employee.Phone);
        command.Parameters.AddWithValue("email", employee.Email);
        command.Parameters.AddWithValue("currentAddress", employee.CurrentAddress);
        command.Parameters.AddWithValue("postId", employee.PostId);
        command.Parameters.AddWithValue("departmentId", employee.DepartmentId);
        command.Parameters.AddWithValue("salary", employee.Salary);
        command.Parameters.AddWithValue("etcInformation", (object?)employee.EtcInformation ?? DBNull.Value);
        command.Parameters.AddWithValue("photo", (object?)employee.Photo ?? DBNull.Value);
        command.Parameters.AddWithValue("isDismissed", employee.IsDismissed);
    }

    private static Employee ReadListItem(NpgsqlDataReader reader)
    {
        var birthPlaceId = reader.GetInt32(5);
        var postId = reader.GetInt32(7);
        var departmentId = reader.GetInt32(9);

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
            Post = new Post(postId, reader.GetString(8), string.Empty),
            DepartmentId = departmentId,
            Department = new Department(departmentId, reader.GetString(10)),
            Salary = reader.GetDecimal(11),
            IsDismissed = reader.GetBoolean(12)
        };
    }

    private static Employee ReadDetails(NpgsqlDataReader reader)
    {
        var birthPlaceId = reader.GetInt32(5);
        var postId = reader.GetInt32(10);
        var departmentId = reader.GetInt32(13);

        return new Employee
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            Surname = reader.GetString(2),
            MiddleName = reader.GetString(3),
            BirthDate = reader.GetDateTime(4),
            BirthPlaceId = birthPlaceId,
            BirthPlace = new City(birthPlaceId, reader.GetString(6), string.Empty),
            Phone = reader.GetString(7),
            Email = reader.GetString(8),
            CurrentAddress = reader.GetString(9),
            PostId = postId,
            Post = new Post(
                postId,
                reader.GetString(11),
                reader.IsDBNull(12) ? string.Empty : reader.GetString(12)),
            DepartmentId = departmentId,
            Department = new Department(departmentId, reader.GetString(14)),
            Salary = reader.GetDecimal(15),
            EtcInformation = reader.IsDBNull(16) ? null : reader.GetString(16),
            Photo = reader.IsDBNull(17) ? null : (byte[])reader[17],
            IsDismissed = reader.GetBoolean(18)
        };
    }
}
