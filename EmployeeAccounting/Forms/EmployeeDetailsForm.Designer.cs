#nullable enable

namespace EmployeeAccounting.Forms;

partial class EmployeeDetailsForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblSurname = null!;
    private TextBox txtSurname = null!;
    private Label lblName = null!;
    private TextBox txtName = null!;
    private Label lblMiddleName = null!;
    private TextBox txtMiddleName = null!;
    private Label lblBirthDate = null!;
    private DateTimePicker dtpBirthDate = null!;
    private Label lblBirthPlace = null!;
    private ComboBox cmbBirthPlace = null!;
    private Label lblPost = null!;
    private ComboBox cmbPost = null!;
    private Label lblDepartment = null!;
    private ComboBox cmbDepartment = null!;
    private Label lblPhone = null!;
    private TextBox txtPhone = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblAddress = null!;
    private TextBox txtAddress = null!;
    private Label lblSalary = null!;
    private NumericUpDown numSalary = null!;
    private Label lblEtc = null!;
    private TextBox txtEtc = null!;
    private PictureBox picPhoto = null!;
    private Button btnPhoto = null!;
    private Label lblStatus = null!;
    private Button btnReload = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblSurname = new Label();
        txtSurname = new TextBox();
        lblName = new Label();
        txtName = new TextBox();
        lblMiddleName = new Label();
        txtMiddleName = new TextBox();
        lblBirthDate = new Label();
        dtpBirthDate = new DateTimePicker();
        lblBirthPlace = new Label();
        cmbBirthPlace = new ComboBox();
        lblPost = new Label();
        cmbPost = new ComboBox();
        lblDepartment = new Label();
        cmbDepartment = new ComboBox();
        lblPhone = new Label();
        txtPhone = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblAddress = new Label();
        txtAddress = new TextBox();
        lblSalary = new Label();
        numSalary = new NumericUpDown();
        lblEtc = new Label();
        txtEtc = new TextBox();
        picPhoto = new PictureBox();
        btnPhoto = new Button();
        lblStatus = new Label();
        btnReload = new Button();
        btnSave = new Button();
        btnCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)numSalary).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picPhoto).BeginInit();
        SuspendLayout();

        lblSurname.AutoSize = true;
        lblSurname.Location = new Point(20, 20);
        lblSurname.Text = "Фамилия:";
        txtSurname.Location = new Point(150, 16);
        txtSurname.Size = new Size(280, 23);

        lblName.AutoSize = true;
        lblName.Location = new Point(20, 52);
        lblName.Text = "Имя:";
        txtName.Location = new Point(150, 48);
        txtName.Size = new Size(280, 23);

        lblMiddleName.AutoSize = true;
        lblMiddleName.Location = new Point(20, 84);
        lblMiddleName.Text = "Отчество:";
        txtMiddleName.Location = new Point(150, 80);
        txtMiddleName.Size = new Size(280, 23);

        lblBirthDate.AutoSize = true;
        lblBirthDate.Location = new Point(20, 116);
        lblBirthDate.Text = "Дата рождения:";
        dtpBirthDate.Format = DateTimePickerFormat.Short;
        dtpBirthDate.Location = new Point(150, 112);
        dtpBirthDate.MaxDate = DateTime.Today;
        dtpBirthDate.Size = new Size(160, 23);

        lblBirthPlace.AutoSize = true;
        lblBirthPlace.Location = new Point(20, 148);
        lblBirthPlace.Text = "Место рождения:";
        cmbBirthPlace.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBirthPlace.Location = new Point(150, 144);
        cmbBirthPlace.Size = new Size(280, 23);

        lblPost.AutoSize = true;
        lblPost.Location = new Point(20, 180);
        lblPost.Text = "Должность:";
        cmbPost.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPost.Location = new Point(150, 176);
        cmbPost.Size = new Size(280, 23);

        lblDepartment.AutoSize = true;
        lblDepartment.Location = new Point(20, 212);
        lblDepartment.Text = "Отдел:";
        cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDepartment.Location = new Point(150, 208);
        cmbDepartment.Size = new Size(280, 23);

        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(20, 244);
        lblPhone.Text = "Телефон:";
        txtPhone.Location = new Point(150, 240);
        txtPhone.Size = new Size(280, 23);

        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(20, 276);
        lblEmail.Text = "Email:";
        txtEmail.Location = new Point(150, 272);
        txtEmail.Size = new Size(280, 23);

        lblAddress.AutoSize = true;
        lblAddress.Location = new Point(20, 308);
        lblAddress.Text = "Адрес:";
        txtAddress.Location = new Point(150, 304);
        txtAddress.Size = new Size(280, 23);

        lblSalary.AutoSize = true;
        lblSalary.Location = new Point(20, 340);
        lblSalary.Text = "Оклад:";
        numSalary.DecimalPlaces = 2;
        numSalary.Location = new Point(150, 336);
        numSalary.Maximum = 100000000;
        numSalary.Size = new Size(160, 23);

        lblEtc.AutoSize = true;
        lblEtc.Location = new Point(20, 372);
        lblEtc.Text = "Доп. сведения:";
        txtEtc.Location = new Point(150, 368);
        txtEtc.Multiline = true;
        txtEtc.Size = new Size(280, 70);

        picPhoto.BorderStyle = BorderStyle.FixedSingle;
        picPhoto.Location = new Point(460, 16);
        picPhoto.Size = new Size(220, 240);
        picPhoto.SizeMode = PictureBoxSizeMode.Zoom;

        btnPhoto.Location = new Point(460, 266);
        btnPhoto.Size = new Size(220, 28);
        btnPhoto.Text = "Загрузить фото";
        btnPhoto.Click += BtnPhoto_Click;

        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(460, 310);
        lblStatus.Text = "Статус: работает";

        btnReload.Location = new Point(460, 360);
        btnReload.Size = new Size(220, 30);
        btnReload.Name = "btnReload";
        btnReload.Text = "Обновить из базы";
        btnReload.Click += BtnReload_Click;

        btnSave.Location = new Point(460, 400);
        btnSave.Size = new Size(100, 30);
        btnSave.Text = "Сохранить";
        btnSave.Click += BtnSave_Click;

        btnCancel.Location = new Point(580, 400);
        btnCancel.Size = new Size(100, 30);
        btnCancel.Text = "Отмена";
        btnCancel.Click += BtnCancel_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(704, 452);
        Controls.Add(lblSurname);
        Controls.Add(txtSurname);
        Controls.Add(lblName);
        Controls.Add(txtName);
        Controls.Add(lblMiddleName);
        Controls.Add(txtMiddleName);
        Controls.Add(lblBirthDate);
        Controls.Add(dtpBirthDate);
        Controls.Add(lblBirthPlace);
        Controls.Add(cmbBirthPlace);
        Controls.Add(lblPost);
        Controls.Add(cmbPost);
        Controls.Add(lblDepartment);
        Controls.Add(cmbDepartment);
        Controls.Add(lblPhone);
        Controls.Add(txtPhone);
        Controls.Add(lblEmail);
        Controls.Add(txtEmail);
        Controls.Add(lblAddress);
        Controls.Add(txtAddress);
        Controls.Add(lblSalary);
        Controls.Add(numSalary);
        Controls.Add(lblEtc);
        Controls.Add(txtEtc);
        Controls.Add(picPhoto);
        Controls.Add(btnPhoto);
        Controls.Add(lblStatus);
        Controls.Add(btnReload);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "EmployeeDetailsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Карточка сотрудника";
        ((System.ComponentModel.ISupportInitialize)numSalary).EndInit();
        ((System.ComponentModel.ISupportInitialize)picPhoto).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
