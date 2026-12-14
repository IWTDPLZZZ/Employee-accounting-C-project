using EmployeeAccounting.Api;
using EmployeeAccounting.Forms;
using Microsoft.Extensions.Configuration;

namespace EmployeeAccounting;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var options = new ApiClientOptions
            {
                BaseUrl = configuration["Api:BaseUrl"] ?? string.Empty,
                Token = configuration["Api:Token"] ?? string.Empty,
                CertificatePath = configuration["Api:CertificatePath"],
                CertificateThumbprint = configuration["Api:CertificateThumbprint"],
                AllowSelfSignedCertificate =
                    bool.TryParse(configuration["Api:AllowSelfSignedCertificate"], out var allowSelfSigned) &&
                    allowSelfSigned
            };

            using var apiClient = new EmployeeApiClient(options);
            System.Windows.Forms.Application.Run(new MainForm(apiClient));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Не удалось инициализировать подключение к серверу.\n\n" +
                ex.Message,
                "Ошибка подключения",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
