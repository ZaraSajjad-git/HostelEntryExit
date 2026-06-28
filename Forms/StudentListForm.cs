using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp1HostelEntryExitSystem.Models;
using WindowsFormsApp1HostelEntryExitSystem.Services;

namespace WindowsFormsApp1HostelEntryExitSystem.Forms
{
    public class StudentListForm : Form
    {
        private StudentService service = new StudentService();

        private DataGridView grid;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnRefresh;
        private Button btnBack;
        private Label lblRecordCount;

        // ── Teal Blue Uniform Design Tokens ───────────────────────────────────
        private static readonly Color ColPrimary = Color.FromArgb(10, 132, 160); // Pure Teal Blue
        private static readonly Color ColPrimaryDark = Color.FromArgb(6, 100, 124); // Dark Teal Blue
        private static readonly Color ColPrimaryLight = Color.FromArgb(210, 240, 245); // Soft Light Teal
        private static readonly Color ColBackground = Color.FromArgb(245, 247, 250);
        private static readonly Color ColSurface = Color.White;
        private static readonly Color ColBorder = Color.FromArgb(218, 226, 233);
        private static readonly Color ColText = Color.FromArgb(33, 43, 54);
        private static readonly Color ColTextMuted = Color.FromArgb(115, 128, 142);

        // Action Buttons Colors (Matching Teal Accents)
        private static readonly Color ColSuccess = Color.FromArgb(34, 197, 114);
        private static readonly Color ColSuccessDark = Color.FromArgb(22, 160, 90);
        private static readonly Color ColDanger = Color.FromArgb(239, 68, 68);
        private static readonly Color ColDangerDark = Color.FromArgb(220, 38, 38);

        private static readonly Font FontPageTitle = new Font("Segoe UI Semibold", 16, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font FontSub = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontButton = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font FontSearch = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontGrid = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontGridHeader = new Font("Segoe UI Semibold", 10, FontStyle.Bold, GraphicsUnit.Point);

        public StudentListForm()
        {
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Student Management";
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1100, 680);
            this.BackColor = ColBackground;
            this.Font = FontGrid;

            Panel headerMasterStack = new Panel { Dock = DockStyle.Top, Height = 136, BackColor = ColSurface };
            Panel topBar = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = ColPrimary }; // Top Header is Teal Blue

            Panel accent = new Panel { Size = new Size(4, 70), BackColor = ColPrimaryDark, Dock = DockStyle.Left };
            topBar.Controls.Add(accent);

            btnBack = new Button
            {
                Text = "‹",
                Size = new Size(38, 38),
                Location = new Point(18, 16),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = ColPrimaryDark,
                Font = new Font("Segoe UI", 18, FontStyle.Bold, GraphicsUnit.Point),
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (s, e) => this.Close();
            topBar.Controls.Add(btnBack);

            Label lblTitle = new Label { Text = "Student Management", Font = FontPageTitle, ForeColor = Color.White, AutoSize = true, Location = new Point(70, 12) };
            topBar.Controls.Add(lblTitle);

            Label lblSub = new Label { Text = "Add, edit, search and remove student records dynamically", Font = FontSub, ForeColor = ColPrimaryLight, AutoSize = true, Location = new Point(72, 40) };
            topBar.Controls.Add(lblSub);

            Panel toolbar = new Panel { Dock = DockStyle.Bottom, Height = 66, BackColor = ColSurface, Padding = new Padding(24, 0, 24, 0) };
            toolbar.Paint += (s, e) => { using (var pen = new Pen(ColBorder, 1)) e.Graphics.DrawLine(pen, 0, toolbar.Height - 1, toolbar.Width, toolbar.Height - 1); };

            Panel searchArea = new Panel { Size = new Size(500, 66), Location = new Point(24, 0), BackColor = Color.Transparent, Dock = DockStyle.Left };
            txtSearch = new TextBox { Width = 320, Location = new Point(46, 18), Font = FontSearch, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(245, 247, 250), ForeColor = ColTextMuted };
            txtSearch.Text = "🔍  Search by name, reg no, department…";
            txtSearch.GotFocus += (s, e) => { if (txtSearch.ForeColor == ColTextMuted) { txtSearch.Text = ""; txtSearch.ForeColor = ColText; txtSearch.BackColor = Color.White; } };
            txtSearch.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearch.Text)) { txtSearch.Text = "🔍  Search by name, reg no, department…"; txtSearch.ForeColor = ColTextMuted; txtSearch.BackColor = Color.FromArgb(245, 247, 250); } };
            txtSearch.TextChanged += TxtSearch_TextChanged;
            searchArea.Controls.Add(txtSearch);

            lblRecordCount = new Label { Text = "0 records", Font = FontSub, ForeColor = ColTextMuted, AutoSize = true, Location = new Point(376, 23) };
            searchArea.Controls.Add(lblRecordCount);
            toolbar.Controls.Add(searchArea);

            FlowLayoutPanel actionsArea = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, WrapContents = false, AutoSize = true, Height = 66, BackColor = Color.Transparent, Dock = DockStyle.Right, Padding = new Padding(0, 16, 0, 0) };

            btnDelete = MakeToolbarButton("✕  Delete", ColDanger, ColDangerDark, Color.White);
            btnEdit = MakeToolbarButton("✎  Edit", ColPrimary, ColPrimaryDark, Color.White);
            btnAdd = MakeToolbarButton("＋  Add", ColSuccess, ColSuccessDark, Color.White);
            btnRefresh = MakeToolbarButton("⟳  Refresh", ColPrimaryDark, Color.FromArgb(4, 75, 93), Color.White);

            btnRefresh.Click += BtnRefresh_Click;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            actionsArea.Controls.Add(btnDelete);
            actionsArea.Controls.Add(btnEdit);
            actionsArea.Controls.Add(btnAdd);
            actionsArea.Controls.Add(btnRefresh);
            toolbar.Controls.Add(actionsArea);

            headerMasterStack.Controls.Add(topBar);
            headerMasterStack.Controls.Add(toolbar);
            this.Controls.Add(headerMasterStack);

            Panel gridWrapper = new Panel { Dock = DockStyle.Fill, BackColor = ColBackground, Padding = new Padding(24) };
            grid = new DataGridView { Dock = DockStyle.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, ReadOnly = true, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false, RowHeadersVisible = false, BorderStyle = BorderStyle.None, BackgroundColor = ColSurface, GridColor = ColBorder, Font = FontGrid, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None, EnableHeadersVisualStyles = false, RowTemplate = { Height = 44 }, Cursor = Cursors.Hand };

            grid.ColumnHeadersDefaultCellStyle.BackColor = ColPrimary;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = FontGridHeader;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(12, 0, 0, 0);
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColPrimary;
            grid.ColumnHeadersHeight = 48;

            grid.DefaultCellStyle.BackColor = ColSurface;
            grid.DefaultCellStyle.ForeColor = ColText;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 245, 248);
            grid.DefaultCellStyle.SelectionForeColor = ColText;
            grid.DefaultCellStyle.Padding = new Padding(12, 0, 0, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 251, 252);
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 245, 248);
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColText;

            gridWrapper.Controls.Add(grid);
            this.Controls.Add(gridWrapper);

            headerMasterStack.BringToFront();
            gridWrapper.BringToFront();
        }

        private static Button MakeToolbarButton(string text, Color bg, Color hover, Color fg)
        {
            var btn = new Button { Text = text, Size = new Size(115, 34), Font = FontButton, ForeColor = fg, BackColor = bg, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Margin = new Padding(8, 0, 0, 0) };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = hover;
            btn.MouseLeave += (s, e) => btn.BackColor = bg;
            return btn;
        }

        // ── FIXED: Database cache clear logic added ──────────────────────────
        private void LoadData()
        {
            try
            {
                // Entity Framework memory cache clear karne ke liye service reset
                service = new StudentService();

                var data = service.GetAllStudents();

                // UI list force refresh logic
                grid.DataSource = null;
                grid.DataSource = data.ToList();

                lblRecordCount.Text = $"{data.Count} record{(data.Count == 1 ? "" : "s")}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching records: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.ForeColor == ColTextMuted) return;
            string key = txtSearch.Text.ToLower().Trim();
            var data = service.GetAllStudents();

            if (string.IsNullOrEmpty(key))
            {
                grid.DataSource = null;
                grid.DataSource = data.ToList();
                lblRecordCount.Text = $"{data.Count} records";
                return;
            }

            var filtered = data.Where(s =>
                (s.StudentName != null && s.StudentName.ToLower().Contains(key)) ||
                (s.RegistrationNo != null && s.RegistrationNo.ToLower().Contains(key)) ||
                (s.Department != null && s.Department.ToLower().Contains(key))
            ).ToList();

            grid.DataSource = null;
            grid.DataSource = filtered;
            lblRecordCount.Text = $"{filtered.Count} record{(filtered.Count == 1 ? "" : "s")}";
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (StudentForm frm = new StudentForm())
            {
                frm.ShowDialog();
            }
            LoadData();
        }

        // ── FIXED: Fresh snapshot fetched before edit ────────────────────────
        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            Student selected = grid.CurrentRow.DataBoundItem as Student;
            if (selected == null) return;

            // Direct UI row ke bajaye database se fresh entity snapshot uthayen
            var freshStudent = service.GetStudentById(selected.StudentId);

            if (freshStudent != null)
            {
                using (StudentForm frm = new StudentForm(freshStudent))
                {
                    frm.ShowDialog();
                }
                LoadData(); // Close hote hi instant display refresh hoga
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;
            Student selected = grid.CurrentRow.DataBoundItem as Student;
            if (selected == null) return;

            if (MessageBox.Show($"Delete student \"{selected.StudentName}\"?\nThis action cannot be undone.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                service.DeleteStudent(selected.StudentId);
                LoadData();
            }
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}