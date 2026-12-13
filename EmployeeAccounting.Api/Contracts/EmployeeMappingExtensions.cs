using EmployeeAccounting.Domain.Entities;

namespace EmployeeAccounting.Api.Contracts;

public static class EmployeeMappingExtensions
{
    public static EmployeeListItemDto ToListItemDto(this Employee employee)
    {
        return new EmployeeListItemDto(
            employee.Id ?? 0,
            employee.Surname,
            employee.Name,
            employee.MiddleName,
            employee.BirthDate,
            employee.BirthPlaceId,
            employee.BirthPlace?.Name ?? string.Empty,
            employee.PostId,
            employee.Post?.Name,
            employee.DepartmentId,
            employee.Department?.Name,
            employee.Salary,
            employee.IsDismissed);
    }

    public static EmployeeDetailsDto ToDetailsDto(this Employee employee)
    {
        return new EmployeeDetailsDto(
            employee.Id ?? 0,
            employee.Surname,
            employee.Name,
            employee.MiddleName,
            employee.BirthDate,
            employee.BirthPlaceId,
            employee.BirthPlace?.Name ?? string.Empty,
            employee.Phone,
            employee.Email,
            employee.CurrentAddress,
            employee.PostId,
            employee.Post?.Name,
            employee.DepartmentId,
            employee.Department?.Name,
            employee.Salary,
            employee.EtcInformation,
            employee.Photo,
            employee.IsDismissed);
    }

    public static Employee ToEntity(this SaveEmployeeRequest request, int? id = null)
    {
        return new Employee
        {
            Id = id,
            Surname = request.Surname.Trim(),
            Name = request.Name.Trim(),
            MiddleName = request.MiddleName.Trim(),
            BirthDate = request.BirthDate.Date,
            BirthPlaceId = request.BirthPlaceId,
            Phone = request.Phone?.Trim() ?? string.Empty,
            Email = request.Email?.Trim() ?? string.Empty,
            CurrentAddress = request.CurrentAddress?.Trim() ?? string.Empty,
            PostId = request.PostId is > 0 ? request.PostId : null,
            DepartmentId = request.DepartmentId is > 0 ? request.DepartmentId : null,
            Salary = request.Salary,
            EtcInformation = string.IsNullOrWhiteSpace(request.EtcInformation) ? null : request.EtcInformation.Trim(),
            Photo = request.Photo,
            IsDismissed = request.IsDismissed
        };
    }
}
