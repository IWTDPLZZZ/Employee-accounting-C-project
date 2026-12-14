namespace EmployeeAccounting.Api;

public class ApiClientOptions
{
    public string BaseUrl { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string? CertificatePath { get; set; }
    public string? CertificateThumbprint { get; set; }
    public bool AllowSelfSignedCertificate { get; set; }
}
