namespace EmployeeAccounting.Api.Contracts;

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
