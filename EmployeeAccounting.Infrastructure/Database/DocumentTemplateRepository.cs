using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAccounting.Infrastructure.Database;

public class DocumentTemplateRepository : IDocumentTemplateRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public DocumentTemplateRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<DocumentTemplate?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.DocumentTemplates
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }
}
