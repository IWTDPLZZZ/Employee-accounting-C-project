#nullable enable

namespace EmployeeAccounting.Forms;

partial class EmployeeDetailsForm
{
    private System.ComponentModel.IContainer? components = null;
    private GroupBox grpBasic = null!;
    private GroupBox grpContacts = null!;
    private GroupBox grpJob = null!;
    private GroupBox grpPhoto = null!;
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
    private Button btnDocument = null!;
    private Button btnReload = null!;
    private Button btnSave = null!;
    private Button btnCancel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _tips.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grpBasic = new GroupBox();
        grpContacts = new GroupBox();
        grpJob = new GroupBox();
        grpPhoto = new GroupBox();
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
        btnDocument = new Button();
        btnReload = new Button();
        btnSave = new Button();
        btnCancel = new Button();
        grpBasic.SuspendLayout();
        grpContacts.SuspendLayout();
        grpJob.SuspendLayout();
        grpPhoto.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numSalary).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picPhoto).BeginInit();
        SuspendLayout();

        grpBasic.Location = new Point(12, 12);
        grpBasic.Name = "grpBasic";
        grpBasic.Size = new Size(430, 186);
        grpBasic.Text = "Основные сведения";

        lblSurname.AutoSize = true;
        lblSurname.Location = new Point(14, 27);
        lblSurname.Text = "Фамилия:";
        txtSurname.Location = new Point(134, 24);
        txtSurname.Size = new Size(280, 23);

        lblName.AutoSize = true;
        lblName.Location = new Point(14, 57);
        lblName.Text = "Имя:";
        txtName.Location = new Point(134, 54);
        txtName.Size = new Size(280, 23);

        lblMiddleName.AutoSize = true;
        lblMiddleName.Location = new Point(14, 87);
        lblMiddleName.Text = "Отчество:";
        txtMiddleName.Location = new Point(134, 84);
        txtMiddleName.Size = new Size(280, 23);

        lblBirthDate.AutoSize = true;
        lblBirthDate.Location = new Point(14, 117);
        lblBirthDate.Text = "Дата рождения:";
        dtpBirthDate.Format = DateTimePickerFormat.Short;
        dtpBirthDate.Location = new Point(134, 114);
        dtpBirthDate.MaxDate = DateTime.Today;
        dtpBirthDate.ShowCheckBox = true;
        dtpBirthDate.Size = new Size(160, 23);

        lblBirthPlace.AutoSize = true;
        lblBirthPlace.Location = new Point(14, 147);
        lblBirthPlace.Text = "Место рождения:";
        cmbBirthPlace.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbBirthPlace.Location = new Point(134, 144);
        cmbBirthPlace.Size = new Size(280, 23);

        grpBasic.Controls.Add(lblSurname);
        grpBasic.Controls.Add(txtSurname);
        grpBasic.Controls.Add(lblName);
        grpBasic.Controls.Add(txtName);
        grpBasic.Controls.Add(lblMiddleName);
        grpBasic.Controls.Add(txtMiddleName);
        grpBasic.Controls.Add(lblBirthDate);
        grpBasic.Controls.Add(dtpBirthDate);
        grpBasic.Controls.Add(lblBirthPlace);
        grpBasic.Controls.Add(cmbBirthPlace);

        grpContacts.Location = new Point(12, 206);
        grpContacts.Name = "grpContacts";
        grpContacts.Size = new Size(430, 126);
        grpContacts.Text = "Контакты";

        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(14, 27);
        lblPhone.Text = "Телефон:";
        txtPhone.Location = new Point(134, 24);
        txtPhone.Size = new Size(280, 23);

        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(14, 57);
        lblEmail.Text = "Email:";
        txtEmail.Location = new Point(134, 54);
        txtEmail.Size = new Size(280, 23);

        lblAddress.AutoSize = true;
        lblAddress.Location = new Point(14, 87);
        lblAddress.Text = "Адрес:";
        txtAddress.Location = new Point(134, 84);
        txtAddress.Size = new Size(280, 23);

        grpContacts.Controls.Add(lblPhone);
        grpContacts.Controls.Add(txtPhone);
        grpContacts.Controls.Add(lblEmail);
        grpContacts.Controls.Add(txtEmail);
        grpContacts.Controls.Add(lblAddress);
        grpContacts.Controls.Add(txtAddress);

        grpJob.Location = new Point(12, 340);
        grpJob.Name = "grpJob";
        grpJob.Size = new Size(430, 204);
        grpJob.Text = "Работа и оклад";

        lblPost.AutoSize = true;
        lblPost.Location = new Point(14, 27);
        lblPost.Text = "Должность:";
        cmbPost.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPost.Location = new Point(134, 24);
        cmbPost.Size = new Size(280, 23);

        lblDepartment.AutoSize = true;
        lblDepartment.Location = new Point(14, 57);
        lblDepartment.Text = "Отдел:";
        cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDepartment.Location = new Point(134, 54);
        cmbDepartment.Size = new Size(280, 23);

        lblSalary.AutoSize = true;
        lblSalary.Location = new Point(14, 87);
        lblSalary.Text = "Оклад:";
        numSalary.DecimalPlaces = 2;
        numSalary.Location = new Point(134, 84);
        numSalary.Maximum = 100000000;
        numSalary.Size = new Size(160, 23);

        lblEtc.AutoSize = true;
        lblEtc.Location = new Point(14, 117);
        lblEtc.Text = "Доп. сведения:";
        txtEtc.Location = new Point(134, 114);
        txtEtc.Multiline = true;
        txtEtc.Size = new Size(280, 72);

        grpJob.Controls.Add(lblPost);
        grpJob.Controls.Add(cmbPost);
        grpJob.Controls.Add(lblDepartment);
        grpJob.Controls.Add(cmbDepartment);
        grpJob.Controls.Add(lblSalary);
        grpJob.Controls.Add(numSalary);
        grpJob.Controls.Add(lblEtc);
        grpJob.Controls.Add(txtEtc);

        grpPhoto.Location = new Point(454, 12);
        grpPhoto.Name = "grpPhoto";
        grpPhoto.Size = new Size(248, 320);
        grpPhoto.Text = "Фотография";

        picPhoto.BorderStyle = BorderStyle.FixedSingle;
        picPhoto.Location = new Point(14, 24);
        picPhoto.Size = new Size(220, 240);
        picPhoto.SizeMode = PictureBoxSizeMode.Zoom;

        btnPhoto.Location = new Point(14, 274);
        btnPhoto.Size = new Size(220, 30);
        btnPhoto.Text = "Загрузить фото";
        btnPhoto.Click += BtnPhoto_Click;

        grpPhoto.Controls.Add(picPhoto);
        grpPhoto.Controls.Add(btnPhoto);

        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(454, 348);
        lblStatus.Text = "Статус: работает";

        btnDocument.Location = new Point(454, 418);
        btnDocument.Size = new Size(248, 32);
        btnDocument.Name = "btnDocument";
        btnDocument.Text = "Документ";
        btnDocument.Click += BtnDocument_Click;

        btnReload.Location = new Point(454, 464);
        btnReload.Size = new Size(248, 32);
        btnReload.Name = "btnReload";
        btnReload.Text = "Обновить из базы";
        btnReload.Click += BtnReload_Click;

        btnSave.Location = new Point(454, 512);
        btnSave.Size = new Size(118, 32);
        btnSave.Text = "Сохранить";
        btnSave.Click += BtnSave_Click;

        btnCancel.Location = new Point(584, 512);
        btnCancel.Size = new Size(118, 32);
        btnCancel.Text = "Отмена";
        btnCancel.Click += BtnCancel_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(714, 558);
        Controls.Add(grpBasic);
        Controls.Add(grpContacts);
        Controls.Add(grpJob);
        Controls.Add(grpPhoto);
        Controls.Add(lblStatus);
        Controls.Add(btnDocument);
        Controls.Add(btnReload);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "EmployeeDetailsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Карточка сотрудника";
        grpBasic.ResumeLayout(false);
        grpBasic.PerformLayout();
        grpContacts.ResumeLayout(false);
        grpContacts.PerformLayout();
        grpJob.ResumeLayout(false);
        grpJob.PerformLayout();
        grpPhoto.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numSalary).EndInit();
        ((System.ComponentModel.ISupportInitialize)picPhoto).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
