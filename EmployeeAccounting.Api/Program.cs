using EmployeeAccounting.Api.Middleware;
using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Services;
using EmployeeAccounting.Infrastructure.Database;
using EmployeeAccounting.Infrastructure.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 16 * 1024 * 1024;
});

var defaultConnection = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("В конфигурации нет строки DefaultConnection.");

builder.Services.AddDbContextFactory<AppDbContext>(options => options.UseNpgsql(defaultConnection));
builder.Services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IDictionaryRepository, DictionaryRepository>();
builder.Services.AddScoped<IDocumentTemplateRepository, DocumentTemplateRepository>();
builder.Services.AddTransient<IEmployeeDocumentGenerator, AsposeEmployeeDocumentGenerator>();
builder.Services.AddTransient<EmployeeValidator>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<EmployeeDocumentService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Employee Accounting API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "Token",
        In = ParameterLocation.Header
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

var httpsPort = builder.Configuration.GetValue<int?>("HttpsRedirection:HttpsPort");
builder.Services.AddHttpsRedirection(options =>
{
    options.RedirectStatusCode = StatusCodes.Status307TemporaryRedirect;
    if (httpsPort is > 0)
    {
        options.HttpsPort = httpsPort.Value;
    }
});

var app = builder.Build();

const int maxInitAttempts = 5;
for (var attempt = 1; ; attempt++)
{
    try
    {
        using var scope = app.Services.CreateScope();
        var initializer = scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>();
        await initializer.InitializeAsync();
        break;
    }
    catch (Exception ex) when (attempt < maxInitAttempts)
    {
        app.Logger.LogWarning(ex, "Database initialization attempt {Attempt} failed, retrying...", attempt);
        await Task.Delay(TimeSpan.FromSeconds(2));
    }
}

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseSwagger();
app.UseSwaggerUI();
app.UseMiddleware<ApiTokenMiddleware>();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapControllers();

app.Run();
