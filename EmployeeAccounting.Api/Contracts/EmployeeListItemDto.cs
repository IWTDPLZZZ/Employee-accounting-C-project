namespace EmployeeAccounting.Api.Contracts;

public record EmployeeListItemDto(
    int Id,
    string Surname,
    string Name,
    string MiddleName,
    DateTime BirthDate,
    int BirthPlaceId,
    string BirthPlaceName,
    int? PostId,
    string? PostName,
    int? DepartmentId,
    string? DepartmentName,
    decimal Salary,
    bool IsDismissed);
