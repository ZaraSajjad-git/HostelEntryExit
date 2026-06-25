using System;
using System.Drawing;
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

        private Panel header;

        public StudentListForm()
        {
            InitializeUI();
            LoadData();

            this.Resize += Form_Resize;
        }

        private void InitializeUI()
        {
            // FULL SCREEN FORM
            this.Text = "Student Management System";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);

            header = new Panel();
            header.Height = 120;
            header.Dock = DockStyle.Top;
            header.BackColor = Color.FromArgb(20, 30, 50);

            Label title = new Label();
            title.Text = "STUDENT MANAGEMENT SYSTEM";
            title.ForeColor = Color.White;
            title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            title.AutoSize = true;

            // IMPORTANT: add first, then position
            header.Controls.Add(title);

            // center properly inside header (both X + Y)
            title.Location = new Point(
                (header.Width - title.Width) / 2,
                (header.Height - title.Height) / 2
            );

            // handle resize so it stays centered
            header.Resize += (s, e) =>
            {
                title.Location = new Point(
                    (header.Width - title.Width) / 2,
                    (header.Height - title.Height) / 2
                );
            };

            this.Controls.Add(header);
            // BACK BUTTON
            btnBack = new Button();
            btnBack.Text = "←";
            btnBack.Size = new Size(45, 45);
            btnBack.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.ForeColor = Color.White;
            btnBack.BackColor = Color.Transparent;
            btnBack.Cursor = Cursors.Hand;

            btnBack.Click += (s, e) => this.Close();

            header.Controls.Add(btnBack);

            // SEARCH BOX
            txtSearch = new TextBox();
            txtSearch.Text = "Search student...";
            txtSearch.ForeColor = Color.Gray;
            txtSearch.Size = new Size(450, 35);
            txtSearch.Font = new Font("Segoe UI", 11);

            txtSearch.GotFocus += (s, e) =>
            {
                if (txtSearch.ForeColor == Color.Gray)
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                }
            };

            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Search student...";
                    txtSearch.ForeColor = Color.Gray;
                }
            };

            txtSearch.TextChanged += TxtSearch_TextChanged;

            // BUTTONS
            btnAdd = CreateButton("➕ Add", Color.SeaGreen);
            btnEdit = CreateButton("✏ Edit", Color.Orange);
            btnDelete = CreateButton("🗑 Delete", Color.Crimson);
            btnRefresh = CreateButton("🔄 Refresh", Color.SteelBlue);

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnRefresh.Click += BtnRefresh_Click;

            // GRID
            grid = new DataGridView();
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AllowUserToAddRows = false;
            grid.Font = new Font("Segoe UI", 10);

            this.Controls.Add(txtSearch);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnEdit);
            this.Controls.Add(btnDelete);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(grid);

            CenterControls();
        }

        private Button CreateButton(string text, Color color)
        {
            return new Button()
            {
                Text = text,
                Size = new Size(140, 40),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void Form_Resize(object sender, EventArgs e)
        {
            CenterControls();
        }

        private void CenterControls()
        {
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // BACK BUTTON POSITION
            btnBack.Location = new Point(15, 25);

            // CENTER TITLE
            foreach (Control c in header.Controls)
            {
                if (c is Label)
                    c.Left = (header.Width - c.Width) / 2;
            }

            // SEARCH CENTER
            txtSearch.Left = (w - txtSearch.Width) / 2;
            txtSearch.Top = 130;

            // BUTTON ROW CENTER
            int spacing = 160;
            int total = spacing * 4;
            int startX = (w - total) / 2;

            btnAdd.Location = new Point(startX, 180);
            btnEdit.Location = new Point(startX + spacing, 180);
            btnDelete.Location = new Point(startX + spacing * 2, 180);
            btnRefresh.Location = new Point(startX + spacing * 3, 180);

            // GRID FULL WIDTH
            grid.Width = w - 120;
            grid.Height = h - 300;

            grid.Left = (w - grid.Width) / 2;
            grid.Top = 250;
        }

        private void LoadData()
        {
            grid.DataSource = service.GetAllStudents();
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string key = txtSearch.Text.ToLower();
            var data = service.GetAllStudents();

            grid.DataSource = data.Where(s =>
                s.StudentName.ToLower().Contains(key) ||
                s.RegistrationNo.ToLower().Contains(key) ||
                s.Department.ToLower().Contains(key)
            ).ToList();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            new StudentForm().ShowDialog();
            LoadData();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;

            Student selected = grid.CurrentRow.DataBoundItem as Student;
            if (selected == null) return;

            new StudentForm(selected).ShowDialog();
            LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null) return;

            Student selected = grid.CurrentRow.DataBoundItem as Student;
            if (selected == null) return;

            if (MessageBox.Show("Delete student?", "Confirm",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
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