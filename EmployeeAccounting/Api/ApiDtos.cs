namespace EmployeeAccounting.Api;

public record CityDto(int Id, string Name);

public record DepartmentDto(int Id, string Name);

public record PostDto(int Id, string Name, string Description);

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

public class SaveEmployeeRequest
{
    public string Surname { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public int BirthPlaceId { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CurrentAddress { get; set; } = string.Empty;
    public int? PostId { get; set; }
    public int? DepartmentId { get; set; }
    public decimal Salary { get; set; }
    public string? EtcInformation { get; set; }
    public byte[]? Photo { get; set; }
    public bool IsDismissed { get; set; }
}

public class EmployeeSearchFilter
{
    public string? FullName { get; init; }
    public DateTime? BirthDateFrom { get; init; }
    public DateTime? BirthDateTo { get; init; }
    public int? DepartmentId { get; init; }
    public int? PostId { get; init; }
    public bool IncludeDismissed { get; init; }
}

public class ApiErrorResponse
{
    public List<string>? Errors { get; set; }
    public string? Error { get; set; }
}

public record GeneratedDocumentDto(byte[] Content, string FileName);
