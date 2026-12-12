using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Services;
using EmployeeAccounting.Forms;
using EmployeeAccounting.Infrastructure.Database;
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

            var defaultConnection = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("В appsettings.json нет строки DefaultConnection.");

            var dbContextFactory = new AppDbContextFactory(defaultConnection);

            IDatabaseInitializer initializer = new DatabaseInitializer(dbContextFactory);
            Task.Run(() => initializer.InitializeAsync()).GetAwaiter().GetResult();

            IEmployeeRepository employeeRepository = new EmployeeRepository(dbContextFactory);
            IDictionaryRepository dictionaryRepository = new DictionaryRepository(dbContextFactory);
            var employeeService = new EmployeeService(employeeRepository, new EmployeeValidator());

            System.Windows.Forms.Application.Run(new MainForm(employeeService, dictionaryRepository));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Не удалось подключиться к PostgreSQL или инициализировать базу данных.\n\n" +
                ex.Message,
                "Ошибка подключения",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
