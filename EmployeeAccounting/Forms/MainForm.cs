using System.Diagnostics;
using EmployeeAccounting.Api;

namespace EmployeeAccounting.Forms;

public partial class MainForm : Form
{
    private readonly EmployeeApiClient _apiClient;
    private readonly ToolTip _tips = new();

    public MainForm(EmployeeApiClient apiClient)
    {
        _apiClient = apiClient;
        InitializeComponent();
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        SetupGrid();
        SetupButtons();
        await LoadDictionariesAsync();
        await ReloadEmployeesAsync();
    }

    private void SetupButtons()
    {
        ActionButton.Setup(btnAdd, "+", "Добавить", "Открыть пустую карточку и создать работника.", _tips);
        ActionButton.Setup(btnOpen, "▣", "Карточка", "Открыть сведения выбранного работника. В списке данные не редактируются.", _tips);
        ActionButton.Setup(btnDocument, "⎙", "Документ", "Сформировать карточку сотрудника в формате Word (.docx) для печати.", _tips);
        ActionButton.Setup(btnDismiss, "–", "Уволить", "Отметить работника уволенным, не удаляя запись.", _tips);
        ActionButton.Setup(btnDelete, "×", "Удалить", "Удалить выбранную запись работника.", _tips);
        ActionButton.Setup(btnRefresh, "↻", "Обновить", "Заново загрузить список с сервера.", _tips);
        ActionButton.Setup(btnFilter, "⌕", "Найти", "Искать по ФИО, периоду даты рождения и подразделению.", _tips);
        _tips.SetToolTip(chkBirthFrom, "Если включено, в поиск попадёт дата рождения не раньше этой даты.");
        _tips.SetToolTip(chkBirthTo, "Если включено, в поиск попадёт дата рождения не позже этой даты.");
    }

    private void BirthDateFilter_CheckedChanged(object? sender, EventArgs e)
    {
        dtpBirthFrom.Enabled = chkBirthFrom.Checked;
        dtpBirthTo.Enabled = chkBirthTo.Checked;
    }

    private void SetupGrid()
    {
        dgvEmployees.Columns.Clear();
        dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn { Name = "colId", Visible = false });
        dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFullName", HeaderText = "ФИО" });
        dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBirthDate", HeaderText = "Дата рождения" });
        dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn { Name = "colBirthPlace", HeaderText = "Место рождения" });
        dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn { Name = "colPost", HeaderText = "Должность" });
        dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDepartment", HeaderText = "Отдел" });
        dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSalary", HeaderText = "Оклад" });
        dgvEmployees.Columns.Add(new DataGridViewTextBoxColumn { Name = "colStatus", HeaderText = "Статус" });
    }

    private async Task LoadDictionariesAsync()
    {
        try
        {
            var departments = await _apiClient.GetDepartmentsAsync();
            departments.Insert(0, new DepartmentDto(0, "Все отделы"));
            cmbDepartment.DisplayMember = nameof(DepartmentDto.Name);
            cmbDepartment.ValueMember = nameof(DepartmentDto.Id);
            cmbDepartment.DataSource = departments;

            var posts = await _apiClient.GetPostsAsync();
            posts.Insert(0, new PostDto(0, "Все должности", string.Empty));
            cmbPost.DisplayMember = nameof(PostDto.Name);
            cmbPost.ValueMember = nameof(PostDto.Id);
            cmbPost.DataSource = posts;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить справочники.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task ReloadEmployeesAsync()
    {
        try
        {
            if (chkBirthFrom.Checked && chkBirthTo.Checked && dtpBirthFrom.Value.Date > dtpBirthTo.Value.Date)
            {
                MessageBox.Show("Дата «с» не может быть позже даты «по».", "Поиск",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UseWaitCursor = true;
            var filter = new EmployeeSearchFilter
            {
                FullName = txtSearch.Text.Trim(),
                BirthDateFrom = chkBirthFrom.Checked ? dtpBirthFrom.Value.Date : null,
                BirthDateTo = chkBirthTo.Checked ? dtpBirthTo.Value.Date : null,
                DepartmentId = cmbDepartment.SelectedValue is int departmentId && departmentId > 0 ? departmentId : null,
                PostId = cmbPost.SelectedValue is int postId && postId > 0 ? postId : null,
                IncludeDismissed = chkShowDismissed.Checked
            };

            var list = await _apiClient.GetEmployeesAsync(filter);
            dgvEmployees.Rows.Clear();
            foreach (var employee in list)
            {
                var rowIndex = dgvEmployees.Rows.Add(
                    employee.Id,
                    $"{employee.Surname} {employee.Name} {employee.MiddleName}",
                    employee.BirthDate.ToString("dd.MM.yyyy"),
                    employee.BirthPlaceName,
                    employee.PostName ?? string.Empty,
                    employee.DepartmentName ?? string.Empty,
                    employee.Salary.ToString("0.00"),
                    employee.IsDismissed ? "Уволен" : "Работает");
                if (employee.IsDismissed)
                {
                    dgvEmployees.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Gray;
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить список сотрудников.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private int? SelectedEmployeeId()
    {
        if (dgvEmployees.CurrentRow == null)
        {
            return null;
        }

        return Convert.ToInt32(dgvEmployees.CurrentRow.Cells["colId"].Value);
    }

    private async Task OpenCardAsync(int? employeeId)
    {
        try
        {
            using var form = new EmployeeDetailsForm(_apiClient, employeeId);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                await ReloadEmployeesAsync();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось открыть карточку сотрудника.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnFilter_Click(object? sender, EventArgs e) => await ReloadEmployeesAsync();

    private async void BtnRefresh_Click(object? sender, EventArgs e) => await ReloadEmployeesAsync();

    private async void BtnAdd_Click(object? sender, EventArgs e) => await OpenCardAsync(null);

    private async void BtnOpen_Click(object? sender, EventArgs e)
    {
        var id = SelectedEmployeeId();
        if (id == null)
        {
            MessageBox.Show("Выберите сотрудника в списке.", "Карточка сотрудника",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        await OpenCardAsync(id);
    }

    private async void BtnDocument_Click(object? sender, EventArgs e)
    {
        var id = SelectedEmployeeId();
        if (id == null)
        {
            MessageBox.Show("Выберите сотрудника в списке.", "Документ",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            btnDocument.Enabled = false;
            UseWaitCursor = true;

            var document = await _apiClient.DownloadEmployeeDocumentAsync(id.Value);
            using var dialog = new SaveFileDialog
            {
                Filter = "Документ Word|*.docx",
                FileName = document.FileName
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            await File.WriteAllBytesAsync(dialog.FileName, document.Content);
            if (MessageBox.Show("Документ сохранён. Открыть его сейчас?", "Документ",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сформировать документ.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
            btnDocument.Enabled = true;
        }
    }

    private async void DgvEmployees_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            await OpenCardAsync(SelectedEmployeeId());
        }
    }

    private async void BtnDismiss_Click(object? sender, EventArgs e)
    {
        var id = SelectedEmployeeId();
        if (id == null)
        {
            MessageBox.Show("Выберите сотрудника в списке.", "Увольнение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show("Уволить выбранного сотрудника?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            UseWaitCursor = true;
            await _apiClient.DismissEmployeeAsync(id.Value);
            await ReloadEmployeesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось уволить сотрудника.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private async void BtnDelete_Click(object? sender, EventArgs e)
    {
        var id = SelectedEmployeeId();
        if (id == null)
        {
            MessageBox.Show("Выберите сотрудника в списке.", "Удаление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show("Удалить выбранную запись без возможности восстановления?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            UseWaitCursor = true;
            await _apiClient.DeleteEmployeeAsync(id.Value);
            await ReloadEmployeesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось удалить сотрудника.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }
}
