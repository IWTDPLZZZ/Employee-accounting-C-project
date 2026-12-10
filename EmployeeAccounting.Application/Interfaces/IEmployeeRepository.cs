using EmployeeAccounting.Application.Models;
using EmployeeAccounting.Domain.Entities;

namespace EmployeeAccounting.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetFilteredAsync(EmployeeSearchCriteria criteria, CancellationToken cancellationToken = default);
    Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(Employee employee, CancellationToken cancellationToken = default);
    Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task DismissAsync(int id, CancellationToken cancellationToken = default);
}
