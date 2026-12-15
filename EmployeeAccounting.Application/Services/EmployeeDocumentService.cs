using EmployeeAccounting.Application.Interfaces;

namespace EmployeeAccounting.Application.Services;

public class EmployeeDocumentService
{
    public const string EmployeeCardTemplateCode = "employee_card";

    private readonly IEmployeeRepository _employees;
    private readonly IDocumentTemplateRepository _templates;
    private readonly IEmployeeDocumentGenerator _generator;

    public EmployeeDocumentService(
        IEmployeeRepository employees,
        IDocumentTemplateRepository templates,
        IEmployeeDocumentGenerator generator)
    {
        _employees = employees;
        _templates = templates;
        _generator = generator;
    }

    public async Task<(byte[] Content, string FileName)?> GenerateEmployeeCardAsync(
        int employeeId,
        CancellationToken cancellationToken = default)
    {
        var employee = await _employees.GetByIdAsync(employeeId, cancellationToken);
        if (employee == null)
        {
            return null;
        }

        var template = await _templates.GetByCodeAsync(EmployeeCardTemplateCode, cancellationToken);
        if (template == null || template.Content.Length == 0)
        {
            throw new InvalidOperationException("В базе данных отсутствует шаблон документа сотрудника.");
        }

        var content = _generator.Generate(employee, template.Content);
        var safeSurname = BuildSafeFileNamePart(employee.Surname);
        var fileName = string.IsNullOrEmpty(safeSurname)
            ? $"employee_{employeeId}.docx"
            : $"{safeSurname}_{employeeId}.docx";

        return (content, fileName);
    }

    private static string BuildSafeFileNamePart(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var invalidChars = Path.GetInvalidFileNameChars();
        return new string(value.Trim().Where(c => !invalidChars.Contains(c)).ToArray());
    }
}
