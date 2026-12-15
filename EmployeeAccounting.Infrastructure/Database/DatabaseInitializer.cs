using System.Text;
using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Services;
using EmployeeAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAccounting.Infrastructure.Database;

public class DatabaseInitializer : IDatabaseInitializer
{
    private const string EmployeeCardTemplateFileName = "employee_card_template.docx";
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public DatabaseInitializer(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        await context.Database.MigrateAsync(cancellationToken);

        await SeedDepartmentsAsync(context, cancellationToken);
        await SeedPostsAsync(context, cancellationToken);
        await SeedCitiesAsync(context, cancellationToken);
        await SeedDocumentTemplatesAsync(context, cancellationToken);
    }

    private static async Task SeedDepartmentsAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Departments.AnyAsync(cancellationToken))
        {
            return;
        }

        var departments = (await ReadNonEmptyLinesAsync("department.csv", cancellationToken))
            .Select(name => new Department { Name = name });

        await context.Departments.AddRangeAsync(departments, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedPostsAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Posts.AnyAsync(cancellationToken))
        {
            return;
        }

        var posts = (await ReadNonEmptyLinesAsync("post.csv", cancellationToken))
            .Select(line =>
            {
                var parts = line.Split(';', 2);
                return new Post
                {
                    Name = parts[0].Trim(),
                    Description = parts.Length > 1 ? parts[1].Trim() : string.Empty
                };
            });

        await context.Posts.AddRangeAsync(posts, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedCitiesAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        if (await context.Cities.AnyAsync(cancellationToken))
        {
            return;
        }

        var cities = (await ReadNonEmptyLinesAsync("city.csv", cancellationToken))
            .Select(name => new City { Name = name });

        await context.Cities.AddRangeAsync(cities, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedDocumentTemplatesAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        if (await context.DocumentTemplates.AnyAsync(
                x => x.Code == EmployeeDocumentService.EmployeeCardTemplateCode,
                cancellationToken))
        {
            return;
        }

        var content = await File.ReadAllBytesAsync(
            ResolveTemplatePath(EmployeeCardTemplateFileName),
            cancellationToken);

        await context.DocumentTemplates.AddAsync(
            new DocumentTemplate
            {
                Code = EmployeeDocumentService.EmployeeCardTemplateCode,
                FileName = EmployeeCardTemplateFileName,
                Content = content
            },
            cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task<string[]> ReadNonEmptyLinesAsync(string fileName, CancellationToken cancellationToken)
    {
        var lines = await File.ReadAllLinesAsync(ResolveCsvPath(fileName), Encoding.UTF8, cancellationToken);
        return lines
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToArray();
    }

    private static string ResolveCsvPath(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "csv", fileName);
        if (File.Exists(path))
        {
            return path;
        }

        throw new FileNotFoundException($"Не найден файл справочника: {fileName}", path);
    }

    private static string ResolveTemplatePath(string fileName)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "templates", fileName);
        if (File.Exists(path))
        {
            return path;
        }

        throw new FileNotFoundException($"Не найден шаблон документа: {fileName}", path);
    }
}
