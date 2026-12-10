using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Models;
using EmployeeAccounting.Domain.Entities;

namespace EmployeeAccounting.Application.Services;

public class EmployeeService
{
    private readonly IEmployeeRepository _employees;
    private readonly EmployeeValidator _validator;

    public EmployeeService(IEmployeeRepository employees, EmployeeValidator validator)
    {
        _employees = employees;
        _validator = validator;
    }

    public Task<List<Employee>> GetFilteredAsync(
        EmployeeSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        return _employees.GetFilteredAsync(criteria, cancellationToken);
    }

    public Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return _employees.GetByIdAsync(id, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> CreateAsync(
        Employee employee,
        CancellationToken cancellationToken = default)
    {
        var errors = _validator.Validate(employee);
        if (errors.Count > 0)
        {
            return errors;
        }

        employee.Id = await _employees.CreateAsync(employee, cancellationToken);
        return Array.Empty<string>();
    }

    public async Task<IReadOnlyList<string>> UpdateAsync(
        Employee employee,
        CancellationToken cancellationToken = default)
    {
        var errors = _validator.Validate(employee);
        if (errors.Count > 0)
        {
            return errors;
        }

        await _employees.UpdateAsync(employee, cancellationToken);
        return Array.Empty<string>();
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return _employees.DeleteAsync(id, cancellationToken);
    }

    public Task DismissAsync(int id, CancellationToken cancellationToken = default)
    {
        return _employees.DismissAsync(id, cancellationToken);
    }
}
