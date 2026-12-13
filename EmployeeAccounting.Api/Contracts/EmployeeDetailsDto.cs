namespace EmployeeAccounting.Api.Contracts;

public record EmployeeDetailsDto(
    int Id,
    string Surname,
    string Name,
    string MiddleName,
    DateTime BirthDate,
    int BirthPlaceId,
    string BirthPlaceName,
    string Phone,
    string Email,
    string CurrentAddress,
    int? PostId,
    string? PostName,
    int? DepartmentId,
    string? DepartmentName,
    decimal Salary,
    string? EtcInformation,
    byte[]? Photo,
    bool IsDismissed);
