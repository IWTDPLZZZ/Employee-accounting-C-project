namespace EmployeeAccounting.Api.Contracts;

public record CityDto(int Id, string Name);

public record DepartmentDto(int Id, string Name);

public record PostDto(int Id, string Name, string Description);
