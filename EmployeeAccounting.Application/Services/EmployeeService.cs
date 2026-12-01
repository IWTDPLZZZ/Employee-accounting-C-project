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

    public List<Employee> GetFiltered(EmployeeSearchCriteria criteria)
    {
        return _employees.GetFiltered(criteria);
    }

    public Employee? GetById(int id)
    {
        return _employees.GetById(id);
    }

    public IReadOnlyList<string> Create(Employee employee)
    {
        var errors = _validator.Validate(employee);
        if (errors.Count > 0)
        {
            return errors;
        }

        employee.Id = _employees.Create(employee);
        return Array.Empty<string>();
    }

    public IReadOnlyList<string> Update(Employee employee)
    {
        var errors = _validator.Validate(employee);
        if (errors.Count > 0)
        {
            return errors;
        }

        _employees.Update(employee);
        return Array.Empty<string>();
    }

    public void Delete(int id)
    {
        _employees.Delete(id);
    }

    public void Dismiss(int id)
    {
        _employees.Dismiss(id);
    }
}
