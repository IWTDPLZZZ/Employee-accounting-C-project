namespace EmployeeAccounting.Application.Models;

public class EmployeeSearchCriteria
{
    public string? FullName { get; init; }
    public DateTime? BirthDateFrom { get; init; }
    public DateTime? BirthDateTo { get; init; }
    public int? DepartmentId { get; init; }
    public int? PostId { get; init; }
    public bool IncludeDismissed { get; init; }
}
