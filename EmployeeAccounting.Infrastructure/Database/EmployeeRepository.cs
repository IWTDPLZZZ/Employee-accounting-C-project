using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Models;
using EmployeeAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAccounting.Infrastructure.Database;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public EmployeeRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<Employee>> GetFilteredAsync(
        EmployeeSearchCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        IQueryable<Employee> query = context.Employees.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(criteria.FullName))
        {
            var pattern = "%" + criteria.FullName.Trim() + "%";
            query = query.Where(e =>
                EF.Functions.ILike(e.Surname, pattern) ||
                EF.Functions.ILike(e.Name, pattern) ||
                EF.Functions.ILike(e.MiddleName, pattern) ||
                EF.Functions.ILike(e.Surname + " " + e.Name + " " + e.MiddleName, pattern));
        }

        if (criteria.BirthDateFrom != null)
        {
            var birthFrom = DateTime.SpecifyKind(criteria.BirthDateFrom.Value.Date, DateTimeKind.Unspecified);
            query = query.Where(e => e.BirthDate >= birthFrom);
        }

        if (criteria.BirthDateTo != null)
        {
            var birthTo = DateTime.SpecifyKind(criteria.BirthDateTo.Value.Date, DateTimeKind.Unspecified);
            query = query.Where(e => e.BirthDate <= birthTo);
        }

        if (criteria.DepartmentId is > 0)
        {
            query = query.Where(e => e.DepartmentId == criteria.DepartmentId.Value);
        }

        if (criteria.PostId is > 0)
        {
            query = query.Where(e => e.PostId == criteria.PostId.Value);
        }

        if (!criteria.IncludeDismissed)
        {
            query = query.Where(e => !e.IsDismissed);
        }

        return await query
            .OrderBy(e => e.Surname)
            .ThenBy(e => e.Name)
            .ThenBy(e => e.MiddleName)
            .Select(e => new Employee
            {
                Id = e.Id,
                Name = e.Name,
                Surname = e.Surname,
                MiddleName = e.MiddleName,
                BirthDate = e.BirthDate,
                BirthPlaceId = e.BirthPlaceId,
                BirthPlace = e.BirthPlace,
                PostId = e.PostId,
                Post = e.Post,
                DepartmentId = e.DepartmentId,
                Department = e.Department,
                Salary = e.Salary,
                IsDismissed = e.IsDismissed
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.Employees
            .AsNoTracking()
            .Include(e => e.BirthPlace)
            .Include(e => e.Post)
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<int> CreateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var entity = new Employee
        {
            Name = employee.Name.Trim(),
            Surname = employee.Surname.Trim(),
            MiddleName = employee.MiddleName.Trim(),
            BirthDate = DateTime.SpecifyKind(employee.BirthDate.Date, DateTimeKind.Unspecified),
            BirthPlaceId = employee.BirthPlaceId,
            Phone = employee.Phone?.Trim() ?? string.Empty,
            Email = employee.Email?.Trim() ?? string.Empty,
            CurrentAddress = employee.CurrentAddress?.Trim() ?? string.Empty,
            PostId = employee.PostId is > 0 ? employee.PostId : null,
            DepartmentId = employee.DepartmentId is > 0 ? employee.DepartmentId : null,
            Salary = employee.Salary,
            EtcInformation = string.IsNullOrWhiteSpace(employee.EtcInformation) ? null : employee.EtcInformation.Trim(),
            Photo = employee.Photo,
            IsDismissed = employee.IsDismissed
        };

        await context.Employees.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return entity.Id ?? 0;
    }

    public async Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

        var id = employee.Id ?? 0;
        var existing = await context.Employees.FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
        if (existing == null)
        {
            return;
        }

        existing.Name = employee.Name.Trim();
        existing.Surname = employee.Surname.Trim();
        existing.MiddleName = employee.MiddleName.Trim();
        existing.BirthDate = DateTime.SpecifyKind(employee.BirthDate.Date, DateTimeKind.Unspecified);
        existing.BirthPlaceId = employee.BirthPlaceId;
        existing.Phone = employee.Phone?.Trim() ?? string.Empty;
        existing.Email = employee.Email?.Trim() ?? string.Empty;
        existing.CurrentAddress = employee.CurrentAddress?.Trim() ?? string.Empty;
        existing.PostId = employee.PostId is > 0 ? employee.PostId : null;
        existing.DepartmentId = employee.DepartmentId is > 0 ? employee.DepartmentId : null;
        existing.Salary = employee.Salary;
        existing.EtcInformation = string.IsNullOrWhiteSpace(employee.EtcInformation) ? null : employee.EtcInformation.Trim();
        existing.Photo = employee.Photo;
        existing.IsDismissed = employee.IsDismissed;

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        await context.Employees
            .Where(e => e.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task DismissAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        await context.Employees
            .Where(e => e.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.IsDismissed, true), cancellationToken);
    }
}
