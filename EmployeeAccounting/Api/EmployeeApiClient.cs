using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;

namespace EmployeeAccounting.Api;

public class EmployeeApiClient : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public EmployeeApiClient(ApiClientOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.BaseUrl) ||
            !Uri.TryCreate(options.BaseUrl.Trim(), UriKind.Absolute, out var baseUri) ||
            !string.Equals(baseUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("В appsettings.json необходимо указать HTTPS-адрес сервера (Api:BaseUrl).");
        }

        if (string.IsNullOrWhiteSpace(options.Token))
        {
            throw new InvalidOperationException("В appsettings.json не указан токен доступа (Api:Token).");
        }

        var normalizedBaseUrl = baseUri.ToString().TrimEnd('/') + "/";
        var handler = CreateHttpHandler(options);

        _httpClient = new HttpClient(handler, disposeHandler: true)
        {
            BaseAddress = new Uri(normalizedBaseUrl),
            Timeout = TimeSpan.FromSeconds(30)
        };
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", options.Token.Trim());
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<List<DepartmentDto>> GetDepartmentsAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync("api/dictionaries/departments", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<DepartmentDto>>(JsonOptions, cancellationToken) ?? [];
    }

    public async Task<List<PostDto>> GetPostsAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync("api/dictionaries/posts", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<PostDto>>(JsonOptions, cancellationToken) ?? [];
    }

    public async Task<List<CityDto>> GetCitiesAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync("api/dictionaries/cities", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<CityDto>>(JsonOptions, cancellationToken) ?? [];
    }

    public async Task<List<EmployeeListItemDto>> GetEmployeesAsync(
        EmployeeSearchFilter filter,
        CancellationToken cancellationToken = default)
    {
        var queryParts = new List<string>();

        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            queryParts.Add("fullName=" + Uri.EscapeDataString(filter.FullName.Trim()));
        }

        if (filter.BirthDateFrom != null)
        {
            queryParts.Add("birthDateFrom=" + filter.BirthDateFrom.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        if (filter.BirthDateTo != null)
        {
            queryParts.Add("birthDateTo=" + filter.BirthDateTo.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        if (filter.DepartmentId is > 0)
        {
            queryParts.Add("departmentId=" + filter.DepartmentId.Value.ToString(CultureInfo.InvariantCulture));
        }

        if (filter.PostId is > 0)
        {
            queryParts.Add("postId=" + filter.PostId.Value.ToString(CultureInfo.InvariantCulture));
        }

        if (filter.IncludeDismissed)
        {
            queryParts.Add("includeDismissed=true");
        }

        var url = queryParts.Count > 0
            ? "api/employees?" + string.Join("&", queryParts)
            : "api/employees";

        using var response = await _httpClient.GetAsync(url, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<EmployeeListItemDto>>(JsonOptions, cancellationToken) ?? [];
    }

    public async Task<EmployeeDetailsDto?> GetEmployeeByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/employees/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<EmployeeDetailsDto>(JsonOptions, cancellationToken);
    }

    public async Task<IReadOnlyList<string>> CreateEmployeeAsync(
        SaveEmployeeRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/employees", request, JsonOptions, cancellationToken);
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            return await ReadValidationErrorsAsync(response, cancellationToken);
        }

        await EnsureSuccessAsync(response, cancellationToken);
        return Array.Empty<string>();
    }

    public async Task<IReadOnlyList<string>> UpdateEmployeeAsync(
        int id,
        SaveEmployeeRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PutAsJsonAsync($"api/employees/{id}", request, JsonOptions, cancellationToken);
        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            return await ReadValidationErrorsAsync(response, cancellationToken);
        }

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new InvalidOperationException("Сотрудник не найден.");
        }

        await EnsureSuccessAsync(response, cancellationToken);
        return Array.Empty<string>();
    }

    public async Task DismissEmployeeAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PatchAsync($"api/employees/{id}/dismiss", null, cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new InvalidOperationException("Сотрудник не найден.");
        }

        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task DeleteEmployeeAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.DeleteAsync($"api/employees/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new InvalidOperationException("Сотрудник не найден.");
        }

        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task<GeneratedDocumentDto> DownloadEmployeeDocumentAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/employees/{id}/document", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new InvalidOperationException("Сотрудник не найден.");
        }

        await EnsureSuccessAsync(response, cancellationToken);
        var content = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
            ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('"')
            ?? $"employee_{id}.docx";

        return new GeneratedDocumentDto(content, fileName);
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }

    private static HttpClientHandler CreateHttpHandler(ApiClientOptions options)
    {
        var expectedFileSha256 = LoadCertificateSha256(options.CertificatePath);
        var expectedThumbprint = NormalizeThumbprint(options.CertificateThumbprint);
        var allowSelfSigned = options.AllowSelfSignedCertificate;

        return new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (_, certificate, _, sslPolicyErrors) =>
            {
                if (sslPolicyErrors == SslPolicyErrors.None)
                {
                    return true;
                }

                if (certificate == null)
                {
                    return false;
                }

                if (!string.IsNullOrEmpty(expectedFileSha256))
                {
                    var actualSha256 = certificate.GetCertHashString(HashAlgorithmName.SHA256);
                    return string.Equals(actualSha256, expectedFileSha256, StringComparison.OrdinalIgnoreCase);
                }

                if (!string.IsNullOrEmpty(expectedThumbprint))
                {
                    var actualSha256 = NormalizeThumbprint(certificate.GetCertHashString(HashAlgorithmName.SHA256));
                    var actualSha1 = NormalizeThumbprint(certificate.Thumbprint);
                    return string.Equals(actualSha256, expectedThumbprint, StringComparison.OrdinalIgnoreCase) ||
                           string.Equals(actualSha1, expectedThumbprint, StringComparison.OrdinalIgnoreCase);
                }

                return allowSelfSigned;
            }
        };
    }

    private static string? LoadCertificateSha256(string? certificatePath)
    {
        if (string.IsNullOrWhiteSpace(certificatePath))
        {
            return null;
        }

        var fullPath = Path.IsPathRooted(certificatePath)
            ? certificatePath
            : Path.Combine(AppContext.BaseDirectory, certificatePath);

        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException("Не найден файл SSL-сертификата сервера.", fullPath);
        }

        using var cert = X509CertificateLoader.LoadCertificateFromFile(fullPath);
        return cert.GetCertHashString(HashAlgorithmName.SHA256);
    }

    private static string NormalizeThumbprint(string? thumbprint)
    {
        if (string.IsNullOrWhiteSpace(thumbprint))
        {
            return string.Empty;
        }

        return thumbprint.Replace(":", string.Empty).Replace(" ", string.Empty).Trim();
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new InvalidOperationException("Ошибка авторизации: проверьте токен доступа в appsettings.json.");
        }

        var errors = await TryReadErrorMessagesAsync(response, cancellationToken);
        if (errors.Count > 0)
        {
            throw new InvalidOperationException(string.Join(Environment.NewLine, errors));
        }

        throw new HttpRequestException($"Сервер вернул ошибку {(int)response.StatusCode} ({response.ReasonPhrase}).");
    }

    private static async Task<IReadOnlyList<string>> ReadValidationErrorsAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var errors = await TryReadErrorMessagesAsync(response, cancellationToken);
        return errors.Count > 0 ? errors : ["Сервер отклонил данные (400 Bad Request)."];
    }

    private static async Task<List<string>> TryReadErrorMessagesAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        try
        {
            var payload = await response.Content.ReadFromJsonAsync<ApiErrorResponse>(JsonOptions, cancellationToken);
            if (payload?.Errors is { Count: > 0 })
            {
                return payload.Errors;
            }

            if (!string.IsNullOrWhiteSpace(payload?.Error))
            {
                return [payload.Error];
            }
        }
        catch
        {
        }

        return [];
    }
}
