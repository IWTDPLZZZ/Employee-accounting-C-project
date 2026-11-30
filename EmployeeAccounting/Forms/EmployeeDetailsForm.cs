using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Services;
using EmployeeAccounting.Domain.Entities;

namespace EmployeeAccounting.Forms;

public partial class EmployeeDetailsForm : Form
{
    private readonly EmployeeService _employees;
    private readonly IDictionaryRepository _dictionaries;
    private readonly int? _employeeId;
    private byte[]? _photo;
    private bool _isDismissed;

    public EmployeeDetailsForm(
        EmployeeService employees,
        IDictionaryRepository dictionaries,
        int? employeeId)
    {
        _employees = employees;
        _dictionaries = dictionaries;
        _employeeId = employeeId;
        InitializeComponent();
        LoadDictionaries();
        if (_employeeId != null)
        {
            LoadEmployee(_employeeId.Value);
        }
    }

    private void LoadDictionaries()
    {
        cmbBirthPlace.DisplayMember = nameof(City.Name);
        cmbBirthPlace.ValueMember = nameof(City.Id);
        cmbBirthPlace.DataSource = _dictionaries.GetCities();

        cmbPost.DisplayMember = nameof(Post.Name);
        cmbPost.ValueMember = nameof(Post.Id);
        cmbPost.DataSource = _dictionaries.GetPosts();

        cmbDepartment.DisplayMember = nameof(Department.Name);
        cmbDepartment.ValueMember = nameof(Department.Id);
        cmbDepartment.DataSource = _dictionaries.GetDepartments();
    }

    private void LoadEmployee(int id)
    {
        var employee = _employees.GetById(id);
        if (employee == null)
        {
            MessageBox.Show("Сотрудник не найден.", "Карточка сотрудника",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            DialogResult = DialogResult.Cancel;
            Close();
            return;
        }

        txtSurname.Text = employee.Surname;
        txtName.Text = employee.Name;
        txtMiddleName.Text = employee.MiddleName;
        dtpBirthDate.Value = employee.BirthDate == default ? DateTime.Today : employee.BirthDate;
        cmbBirthPlace.SelectedValue = employee.BirthPlaceId;
        cmbPost.SelectedValue = employee.PostId;
        cmbDepartment.SelectedValue = employee.DepartmentId;
        txtPhone.Text = employee.Phone;
        txtEmail.Text = employee.Email;
        txtAddress.Text = employee.CurrentAddress;
        numSalary.Value = employee.Salary;
        txtEtc.Text = employee.EtcInformation ?? string.Empty;
        _photo = employee.Photo;
        _isDismissed = employee.IsDismissed;
        lblStatus.Text = employee.IsDismissed ? "Статус: уволен" : "Статус: работает";
        ShowPhoto();
    }

    private void ShowPhoto()
    {
        picPhoto.Image?.Dispose();
        picPhoto.Image = null;
        if (_photo == null || _photo.Length == 0)
        {
            return;
        }

        using var stream = new MemoryStream(_photo);
        picPhoto.Image = new Bitmap(stream);
    }

    private void BtnPhoto_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _photo = File.ReadAllBytes(dialog.FileName);
        ShowPhoto();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        var employee = new Employee
        {
            Id = _employeeId ?? 0,
            Surname = txtSurname.Text.Trim(),
            Name = txtName.Text.Trim(),
            MiddleName = txtMiddleName.Text.Trim(),
            BirthDate = dtpBirthDate.Value.Date,
            BirthPlaceId = cmbBirthPlace.SelectedValue is int birthPlaceId ? birthPlaceId : 0,
            PostId = cmbPost.SelectedValue is int postId ? postId : 0,
            DepartmentId = cmbDepartment.SelectedValue is int departmentId ? departmentId : 0,
            Phone = txtPhone.Text.Trim(),
            Email = txtEmail.Text.Trim(),
            CurrentAddress = txtAddress.Text.Trim(),
            Salary = numSalary.Value,
            EtcInformation = string.IsNullOrWhiteSpace(txtEtc.Text) ? null : txtEtc.Text.Trim(),
            Photo = _photo,
            IsDismissed = _isDismissed
        };

        try
        {
            var errors = employee.Id == 0
                ? _employees.Create(employee)
                : _employees.Update(employee);

            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join(Environment.NewLine, errors), "Проверка данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось сохранить сотрудника.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
