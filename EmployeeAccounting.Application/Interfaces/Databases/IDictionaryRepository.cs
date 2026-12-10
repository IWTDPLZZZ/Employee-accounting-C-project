using EmployeeAccounting.Domain.Entities;

namespace EmployeeAccounting.Application.Interfaces;

public interface IDictionaryRepository
{
    Task<List<Department>> GetDepartmentsAsync(CancellationToken cancellationToken = default);
    Task<List<Post>> GetPostsAsync(CancellationToken cancellationToken = default);
    Task<List<City>> GetCitiesAsync(CancellationToken cancellationToken = default);
}
