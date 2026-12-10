using EmployeeAccounting.Application.Interfaces;
using EmployeeAccounting.Application.Services;
using EmployeeAccounting.Domain.Entities;

namespace EmployeeAccounting.Forms;

public partial class EmployeeDetailsForm : Form
{
    private const long MaxPhotoSizeBytes = 10 * 1024 * 1024;
    private readonly EmployeeService _employees;
    private readonly IDictionaryRepository _dictionaries;
    private readonly int? _employeeId;
    private readonly ToolTip _tips = new();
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
        SetupButtons();
        LoadDictionaries();
        if (_employeeId != null)
        {
            LoadEmployee(_employeeId.Value);
        }
        else
        {
            dtpBirthDate.Checked = false;
            btnReload.Enabled = false;
        }
    }

    private void SetupButtons()
    {
        ActionButton.Setup(btnSave, "✓", "Сохранить", "Проверить данные и записать карточку в базу.", _tips);
        ActionButton.Setup(btnCancel, "×", "Отмена", "Закрыть карточку без сохранения.", _tips);
        ActionButton.Setup(btnPhoto, "▣", "Фото", "Загрузить фотографию работника. Размер файла не больше 10 МБ.", _tips);
        ActionButton.Setup(btnReload, "↻", "Обновить", "Заново заполнить поля значениями из базы данных.", _tips);
    }

    private void LoadDictionaries()
    {
        var cities = _dictionaries.GetCities();
        cities.Insert(0, new City(0, "Не выбрано", string.Empty));
        cmbBirthPlace.DisplayMember = nameof(City.Name);
        cmbBirthPlace.ValueMember = nameof(City.Id);
        cmbBirthPlace.DataSource = cities;

        var posts = _dictionaries.GetPosts();
        posts.Insert(0, new Post(0, "Не выбрано", string.Empty));
        cmbPost.DisplayMember = nameof(Post.Name);
        cmbPost.ValueMember = nameof(Post.Id);
        cmbPost.DataSource = posts;

        var departments = _dictionaries.GetDepartments();
        departments.Insert(0, new Department(0, "Не выбрано"));
        cmbDepartment.DisplayMember = nameof(Department.Name);
        cmbDepartment.ValueMember = nameof(Department.Id);
        cmbDepartment.DataSource = departments;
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
        dtpBirthDate.Checked = employee.BirthDate != default;
        dtpBirthDate.Value = employee.BirthDate == default ? DateTime.Today : employee.BirthDate;
        cmbBirthPlace.SelectedValue = employee.BirthPlaceId;
        cmbPost.SelectedValue = employee.PostId ?? 0;
        cmbDepartment.SelectedValue = employee.DepartmentId ?? 0;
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
        using var temp = Image.FromStream(stream);
        picPhoto.Image = new Bitmap(temp);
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

        var previousPhoto = _photo;
        try
        {
            var fileInfo = new FileInfo(dialog.FileName);
            if (fileInfo.Length > MaxPhotoSizeBytes)
            {
                MessageBox.Show("Размер фотографии не должен превышать 10 МБ.", "Фотография",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _photo = File.ReadAllBytes(dialog.FileName);
            ShowPhoto();
        }
        catch (Exception ex)
        {
            _photo = previousPhoto;
            MessageBox.Show("Не удалось загрузить изображение.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        var employee = new Employee
        {
            Id = _employeeId ?? 0,
            Surname = txtSurname.Text.Trim(),
            Name = txtName.Text.Trim(),
            MiddleName = txtMiddleName.Text.Trim(),
            BirthDate = dtpBirthDate.Checked ? dtpBirthDate.Value.Date : default,
            BirthPlaceId = cmbBirthPlace.SelectedValue is int birthPlaceId ? birthPlaceId : 0,
            PostId = cmbPost.SelectedValue is int postId && postId > 0 ? postId : null,
            DepartmentId = cmbDepartment.SelectedValue is int departmentId && departmentId > 0 ? departmentId : null,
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

    private void BtnReload_Click(object? sender, EventArgs e)
    {
        if (_employeeId == null)
        {
            return;
        }

        try
        {
            LoadEmployee(_employeeId.Value);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось обновить данные сотрудника.\n\n" + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
