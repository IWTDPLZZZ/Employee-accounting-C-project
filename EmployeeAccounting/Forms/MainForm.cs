using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Services;
using EmployeeAccounting.Domain.Entities;

namespace EmployeeAccounting.Forms;

public partial class MainForm : Form
{
    private readonly EmployeeService _employees;
    private readonly IDictionaryRepository _dictionaries;

    public MainForm(EmployeeService employees, IDictionaryRepository dictionaries)
    {
        _employees = employees;
        _dictionaries = dictionaries;
        InitializeComponent();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        SetupGrid();
        LoadDictionaries();
        ReloadEmployees();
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

    private void LoadDictionaries()
    {
        var departments = _dictionaries.GetDepartments();
        departments.Insert(0, new Department(0, "Все отделы"));
        cmbDepartment.DisplayMember = nameof(Department.Name);
        cmbDepartment.ValueMember = nameof(Department.Id);
        cmbDepartment.DataSource = departments;

        var posts = _dictionaries.GetPosts();
        posts.Insert(0, new Post(0, "Все должности", string.Empty));
        cmbPost.DisplayMember = nameof(Post.Name);
        cmbPost.ValueMember = nameof(Post.Id);
        cmbPost.DataSource = posts;
    }

    private void ReloadEmployees()
    {
        try
        {
            var filter = new Employee
            {
                Surname = txtSearch.Text.Trim(),
                DepartmentId = cmbDepartment.SelectedValue is int departmentId ? departmentId : 0,
                PostId = cmbPost.SelectedValue is int postId ? postId : 0,
                IsDismissed = chkShowDismissed.Checked
            };

            var list = _employees.GetFiltered(filter);
            dgvEmployees.Rows.Clear();
            foreach (var employee in list)
            {
                var rowIndex = dgvEmployees.Rows.Add(
                    employee.Id,
                    $"{employee.Surname} {employee.Name} {employee.MiddleName}",
                    employee.BirthDate.ToString("dd.MM.yyyy"),
                    employee.BirthPlace?.Name ?? string.Empty,
                    employee.Post?.Name ?? string.Empty,
                    employee.Department?.Name ?? string.Empty,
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
    }

    private int? SelectedEmployeeId()
    {
        if (dgvEmployees.CurrentRow == null)
        {
            return null;
        }

        return Convert.ToInt32(dgvEmployees.CurrentRow.Cells["colId"].Value);
    }

    private void OpenCard(int? employeeId)
    {
        using var form = new EmployeeDetailsForm(_employees, _dictionaries, employeeId);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            ReloadEmployees();
        }
    }

    private void BtnFilter_Click(object? sender, EventArgs e) => ReloadEmployees();

    private void BtnRefresh_Click(object? sender, EventArgs e) => ReloadEmployees();

    private void BtnAdd_Click(object? sender, EventArgs e) => OpenCard(null);

    private void BtnOpen_Click(object? sender, EventArgs e)
    {
        var id = SelectedEmployeeId();
        if (id == null)
        {
            MessageBox.Show("Выберите сотрудника в списке.", "Карточка сотрудника",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        OpenCard(id);
    }

    private void DgvEmployees_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            OpenCard(SelectedEmployeeId());
        }
    }

    private void BtnDismiss_Click(object? sender, EventArgs e)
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
            _employees.Dismiss(id.Value);
            ReloadEmployees();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось уволить сотрудника.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
