using EmployeeAccounting.Domain.Entities;

namespace EmployeeAccounting.Application.Interfaces;

public interface IEmployeeDocumentGenerator
{
    byte[] Generate(Employee employee, byte[] templateContent);
}
