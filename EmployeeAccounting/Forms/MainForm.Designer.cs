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
    private CheckBox chkShowDismissed = null!;
    private Button btnFilter = null!;
    private DataGridView dgvEmployees = null!;
    private Button btnAdd = null!;
    private Button btnOpen = null!;
    private Button btnDismiss = null!;
    private Button btnRefresh = null!;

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
        lblTitle = new Label();
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblDepartment = new Label();
        cmbDepartment = new ComboBox();
        lblPost = new Label();
        cmbPost = new ComboBox();
        chkShowDismissed = new CheckBox();
        btnFilter = new Button();
        dgvEmployees = new DataGridView();
        btnAdd = new Button();
        btnOpen = new Button();
        btnDismiss = new Button();
        btnRefresh = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
        SuspendLayout();

        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Location = new Point(16, 12);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "Список работников организации";

        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(16, 56);
        lblSearch.Name = "lblSearch";
        lblSearch.Text = "ФИО:";

        txtSearch.Location = new Point(58, 52);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(180, 23);

        lblDepartment.AutoSize = true;
        lblDepartment.Location = new Point(254, 56);
        lblDepartment.Name = "lblDepartment";
        lblDepartment.Text = "Отдел:";

        cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDepartment.Location = new Point(300, 52);
        cmbDepartment.Name = "cmbDepartment";
        cmbDepartment.Size = new Size(180, 23);

        lblPost.AutoSize = true;
        lblPost.Location = new Point(496, 56);
        lblPost.Name = "lblPost";
        lblPost.Text = "Должность:";

        cmbPost.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPost.Location = new Point(576, 52);
        cmbPost.Name = "cmbPost";
        cmbPost.Size = new Size(180, 23);

        chkShowDismissed.AutoSize = true;
        chkShowDismissed.Location = new Point(772, 54);
        chkShowDismissed.Name = "chkShowDismissed";
        chkShowDismissed.Text = "Показать уволенных";

        btnFilter.Location = new Point(940, 51);
        btnFilter.Name = "btnFilter";
        btnFilter.Size = new Size(90, 25);
        btnFilter.Text = "Найти";
        btnFilter.Click += BtnFilter_Click;

        dgvEmployees.AllowUserToAddRows = false;
        dgvEmployees.AllowUserToDeleteRows = false;
        dgvEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvEmployees.Location = new Point(16, 90);
        dgvEmployees.MultiSelect = false;
        dgvEmployees.Name = "dgvEmployees";
        dgvEmployees.ReadOnly = true;
        dgvEmployees.RowHeadersVisible = false;
        dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvEmployees.Size = new Size(1014, 460);
        dgvEmployees.CellDoubleClick += DgvEmployees_CellDoubleClick;

        btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAdd.Location = new Point(16, 564);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(140, 28);
        btnAdd.Text = "Добавить";
        btnAdd.Click += BtnAdd_Click;

        btnOpen.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnOpen.Location = new Point(168, 564);
        btnOpen.Name = "btnOpen";
        btnOpen.Size = new Size(160, 28);
        btnOpen.Text = "Открыть карточку";
        btnOpen.Click += BtnOpen_Click;

        btnDismiss.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDismiss.Location = new Point(340, 564);
        btnDismiss.Name = "btnDismiss";
        btnDismiss.Size = new Size(140, 28);
        btnDismiss.Text = "Уволить";
        btnDismiss.Click += BtnDismiss_Click;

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
        Controls.Add(lblSearch);
        Controls.Add(txtSearch);
        Controls.Add(lblDepartment);
        Controls.Add(cmbDepartment);
        Controls.Add(lblPost);
        Controls.Add(cmbPost);
        Controls.Add(chkShowDismissed);
        Controls.Add(btnFilter);
        Controls.Add(dgvEmployees);
        Controls.Add(btnAdd);
        Controls.Add(btnOpen);
        Controls.Add(btnDismiss);
        Controls.Add(btnRefresh);
        MinimumSize = new Size(900, 500);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Список работников организации";
        Load += MainForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
