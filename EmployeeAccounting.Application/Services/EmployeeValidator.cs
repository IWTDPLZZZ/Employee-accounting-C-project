using System.Text.RegularExpressions;
using EmployeeAccounting.Domain.Entities;

namespace EmployeeAccounting.Application.Services;

public class EmployeeValidator
{
    private const int MaxPhotoSizeBytes = 10 * 1024 * 1024;
    private static readonly DateTime MinBirthDate = new(1900, 1, 1);

    public List<string> Validate(Employee employee)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(employee.Surname))
        {
            errors.Add("Укажите фамилию.");
        }

        if (string.IsNullOrWhiteSpace(employee.Name))
        {
            errors.Add("Укажите имя.");
        }

        if (string.IsNullOrWhiteSpace(employee.MiddleName))
        {
            errors.Add("Укажите отчество.");
        }

        if (employee.BirthDate.Date < MinBirthDate || employee.BirthDate.Date > DateTime.Today)
        {
            errors.Add("Укажите корректную дату рождения.");
        }

        if (employee.BirthPlaceId <= 0)
        {
            errors.Add("Укажите место рождения.");
        }

        if (!string.IsNullOrWhiteSpace(employee.Phone))
        {
            var digitCount = employee.Phone.Count(char.IsDigit);
            if (!Regex.IsMatch(employee.Phone, @"^\+?[0-9\s\-\(\)]{7,20}$") ||
                digitCount < 7 || digitCount > 15)
            {
                errors.Add("Некорректный формат телефонного номера.");
            }
        }

        if (!string.IsNullOrWhiteSpace(employee.Email) &&
            !Regex.IsMatch(employee.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            errors.Add("Некорректный формат email.");
        }

        if (employee.Salary < 0)
        {
            errors.Add("Оклад не может быть отрицательным.");
        }

        if (employee.Photo != null && employee.Photo.Length > MaxPhotoSizeBytes)
        {
            errors.Add("Размер фотографии превышает 10 МБ.");
        }

        return errors;
    }
}
