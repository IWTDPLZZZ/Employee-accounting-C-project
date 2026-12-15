#nullable enable

namespace EmployeeAccounting.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label lblTitle = null!;
    private Label lblSearch = null!;
    private TextBox txtSearch = null!;
    private Label lblDepartment = null!;
    private ComboBox cmbDepartment = null!;
    private Label lblPost = null!;
    private ComboBox cmbPost = null!;
    private CheckBox chkBirthFrom = null!;
    private DateTimePicker dtpBirthFrom = null!;
    private CheckBox chkBirthTo = null!;
    private DateTimePicker dtpBirthTo = null!;
    private CheckBox chkShowDismissed = null!;
    private Button btnFilter = null!;
    private Button btnDelete = null!;
    private GroupBox grpSearch = null!;
    private DataGridView dgvEmployees = null!;
    private Button btnAdd = null!;
    private Button btnOpen = null!;
    private Button btnDocument = null!;
    private Button btnDismiss = null!;
    private Button btnRefresh = null!;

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
        lblTitle = new Label();
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblDepartment = new Label();
        cmbDepartment = new ComboBox();
        lblPost = new Label();
        cmbPost = new ComboBox();
        chkBirthFrom = new CheckBox();
        dtpBirthFrom = new DateTimePicker();
        chkBirthTo = new CheckBox();
        dtpBirthTo = new DateTimePicker();
        chkShowDismissed = new CheckBox();
        btnFilter = new Button();
        btnDelete = new Button();
        grpSearch = new GroupBox();
        dgvEmployees = new DataGridView();
        btnAdd = new Button();
        btnOpen = new Button();
        btnDocument = new Button();
        btnDismiss = new Button();
        btnRefresh = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
        grpSearch.SuspendLayout();
        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Location = new Point(16, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Список работников организации";

        grpSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpSearch.Location = new Point(12, 44);
        grpSearch.Name = "grpSearch";
        grpSearch.Size = new Size(1022, 92);
        grpSearch.Text = "Поиск";

        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(12, 28);
        lblSearch.Name = "lblSearch";
        lblSearch.Text = "ФИО:";

        txtSearch.Location = new Point(48, 24);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(170, 23);

        chkBirthFrom.AutoSize = true;
        chkBirthFrom.Location = new Point(230, 26);
        chkBirthFrom.Name = "chkBirthFrom";
        chkBirthFrom.Text = "Дата с";

        dtpBirthFrom.Enabled = false;
        dtpBirthFrom.Format = DateTimePickerFormat.Short;
        dtpBirthFrom.Location = new Point(300, 24);
        dtpBirthFrom.Name = "dtpBirthFrom";
        dtpBirthFrom.Size = new Size(110, 23);
        chkBirthFrom.CheckedChanged += BirthDateFilter_CheckedChanged;

        chkBirthTo.AutoSize = true;
        chkBirthTo.Location = new Point(420, 26);
        chkBirthTo.Name = "chkBirthTo";
        chkBirthTo.Text = "Дата по";

        dtpBirthTo.Enabled = false;
        dtpBirthTo.Format = DateTimePickerFormat.Short;
        dtpBirthTo.Location = new Point(496, 24);
        dtpBirthTo.Name = "dtpBirthTo";
        dtpBirthTo.Size = new Size(110, 23);
        chkBirthTo.CheckedChanged += BirthDateFilter_CheckedChanged;

        lblDepartment.AutoSize = true;
        lblDepartment.Location = new Point(12, 60);
        lblDepartment.Name = "lblDepartment";
        lblDepartment.Text = "Подразделение:";

        cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDepartment.Location = new Point(120, 56);
        cmbDepartment.Name = "cmbDepartment";
        cmbDepartment.Size = new Size(180, 23);

        lblPost.AutoSize = true;
        lblPost.Location = new Point(312, 60);
        lblPost.Name = "lblPost";
        lblPost.Text = "Должность:";

        cmbPost.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPost.Location = new Point(390, 56);
        cmbPost.Name = "cmbPost";
        cmbPost.Size = new Size(180, 23);

        chkShowDismissed.AutoSize = true;
        chkShowDismissed.Location = new Point(586, 58);
        chkShowDismissed.Name = "chkShowDismissed";
        chkShowDismissed.Text = "Показать уволенных";

        btnFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnFilter.Location = new Point(900, 52);
        btnFilter.Name = "btnFilter";
        btnFilter.Size = new Size(100, 28);
        btnFilter.Text = "Найти";
        btnFilter.Click += BtnFilter_Click;

        grpSearch.Controls.Add(lblSearch);
        grpSearch.Controls.Add(txtSearch);
        grpSearch.Controls.Add(chkBirthFrom);
        grpSearch.Controls.Add(dtpBirthFrom);
        grpSearch.Controls.Add(chkBirthTo);
        grpSearch.Controls.Add(dtpBirthTo);
        grpSearch.Controls.Add(lblDepartment);
        grpSearch.Controls.Add(cmbDepartment);
        grpSearch.Controls.Add(lblPost);
        grpSearch.Controls.Add(cmbPost);
        grpSearch.Controls.Add(chkShowDismissed);
        grpSearch.Controls.Add(btnFilter);

        dgvEmployees.AllowUserToAddRows = false;
        dgvEmployees.AllowUserToDeleteRows = false;
        dgvEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvEmployees.EditMode = DataGridViewEditMode.EditProgrammatically;
        dgvEmployees.Location = new Point(16, 148);
        dgvEmployees.MultiSelect = false;
        dgvEmployees.Name = "dgvEmployees";
        dgvEmployees.ReadOnly = true;
        dgvEmployees.RowHeadersVisible = false;
        dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvEmployees.Size = new Size(1014, 400);
        dgvEmployees.CellDoubleClick += DgvEmployees_CellDoubleClick;

        btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAdd.Location = new Point(16, 564);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(116, 28);
        btnAdd.Text = "Добавить";
        btnAdd.Click += BtnAdd_Click;

        btnOpen.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOpen.Location = new Point(140, 564);
        btnOpen.Name = "btnOpen";
        btnOpen.Size = new Size(128, 28);
        btnOpen.Text = "Открыть карточку";
        btnOpen.Click += BtnOpen_Click;

        btnDocument.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDocument.Location = new Point(276, 564);
        btnDocument.Name = "btnDocument";
        btnDocument.Size = new Size(132, 28);
        btnDocument.Text = "Документ";
        btnDocument.Click += BtnDocument_Click;

        btnDismiss.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDismiss.Location = new Point(416, 564);
        btnDismiss.Name = "btnDismiss";
        btnDismiss.Size = new Size(116, 28);
        btnDismiss.Text = "Уволить";
        btnDismiss.Click += BtnDismiss_Click;

        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDelete.Location = new Point(540, 564);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(116, 28);
        btnDelete.Text = "Удалить";
        btnDelete.Click += BtnDelete_Click;

        btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnRefresh.Location = new Point(890, 564);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(140, 28);
        btnRefresh.Text = "Обновить";
        btnRefresh.Click += BtnRefresh_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1046, 604);
        Controls.Add(lblTitle);
        Controls.Add(grpSearch);
        Controls.Add(dgvEmployees);
        Controls.Add(btnAdd);
        Controls.Add(btnOpen);
        Controls.Add(btnDocument);
        Controls.Add(btnDismiss);
        Controls.Add(btnDelete);
        Controls.Add(btnRefresh);
        MinimumSize = new Size(900, 500);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Список работников организации";
        Load += MainForm_Load;
        grpSearch.ResumeLayout(false);
        grpSearch.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
