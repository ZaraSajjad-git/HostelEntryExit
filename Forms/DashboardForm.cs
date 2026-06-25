using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1HostelEntryExitSystem.Services;

namespace WindowsFormsApp1HostelEntryExitSystem.Forms
{
    public class DashboardForm : Form
    {
        private StudentService studentService = new StudentService();

        // Logged-in user ka naam yahan store hoga
        private string loggedInUser;

        private Panel sidebar;
        private Panel header;
        private Panel mainPanel;

        private Label lblTotalStudents;
        private Label lblInsideStudents;
        private Label lblOutsideStudents;

        // Constructor username receive karega
        public DashboardForm(string username)
        {
            loggedInUser = username;

            CreateDashboardUI();
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            lblTotalStudents.Text =
                studentService.GetTotalStudents().ToString();

            lblInsideStudents.Text =
                studentService.GetInsideStudents().ToString();

            lblOutsideStudents.Text =
                studentService.GetOutsideStudents().ToString();
        }

        private void CreateDashboardUI()
        {
            // ================= FORM =================

            this.Text = "Hostel Entry Exit System";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(248, 250, 252);

            // ================= SIDEBAR =================

            sidebar = new Panel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 260;
            sidebar.BackColor = Color.FromArgb(15, 23, 42);

            Label title = new Label();
            title.Text = "🏨 HOSTEL\nSYSTEM";
            title.ForeColor = Color.White;
            title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            title.Location = new Point(30, 40);
            title.AutoSize = true;

            Button btnStudents =
                CreateMenuButton("👨‍🎓 Manage Students", 220);

            Button btnEntry =
                CreateMenuButton("➡ Entry System", 290);

            Button btnExit =
                CreateMenuButton("⬅ Exit System", 360);

            Button btnLogout =
                CreateMenuButton("🚪 Logout", 620);

            // Sidebar Button Events

            btnStudents.Click += (s, e) =>
            {
                new StudentListForm().ShowDialog();
                LoadDashboardData();
            };

            btnEntry.Click += (s, e) =>
            {
                new EntryForm().ShowDialog();
                LoadDashboardData();
            };

            btnExit.Click += (s, e) =>
            {
                new ExitForm().ShowDialog();
                LoadDashboardData();
            };

            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show(
                    "Are you sure you want to logout?",
                    "Confirm Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question)
                    == DialogResult.Yes)
                {
                    LoginForm login = new LoginForm();
                    login.Show();

                    this.Hide();
                }
            };

            sidebar.Controls.Add(title);
            sidebar.Controls.Add(btnStudents);
            sidebar.Controls.Add(btnEntry);
            sidebar.Controls.Add(btnExit);
            sidebar.Controls.Add(btnLogout);

            // ================= HEADER =================

            header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 90;
            header.BackColor = Color.White;

            Label welcome = new Label();
            welcome.Text = $"Welcome, {loggedInUser} 👋";
            welcome.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            welcome.ForeColor = Color.FromArgb(31, 41, 55);
            welcome.Location = new Point(320, 25);
            welcome.AutoSize = true;

            header.Controls.Add(welcome);

            // ================= MAIN PANEL =================

            mainPanel = new Panel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.BackColor = Color.FromArgb(248, 250, 252);

            // Statistics Cards

            Panel card1 = CreateCard(
                "📚 Total Students",
                new Point(60, 80),
                Color.FromArgb(59, 130, 246));

            Panel card2 = CreateCard(
                "🏠 Students Inside",
                new Point(380, 80),
                Color.FromArgb(16, 185, 129));

            Panel card3 = CreateCard(
                "🚶 Students Outside",
                new Point(700, 80),
                Color.FromArgb(245, 158, 11));

            lblTotalStudents = (Label)card1.Controls[1];
            lblInsideStudents = (Label)card2.Controls[1];
            lblOutsideStudents = (Label)card3.Controls[1];

            // Navigation Cards

            Panel nav1 = CreateBigCard(
                "👨‍🎓\nManage Students",
                new Point(60, 300),
                Color.FromArgb(99, 102, 241));

            Panel nav2 = CreateBigCard(
                "➡\nEntry System",
                new Point(380, 300),
                Color.FromArgb(6, 182, 212));

            Panel nav3 = CreateBigCard(
                "⬅\nExit System",
                new Point(700, 300),
                Color.FromArgb(239, 68, 68));

            // Card Click Events

            nav1.Click += OpenStudentList;
            nav1.Controls[0].Click += OpenStudentList;

            nav2.Click += OpenEntryForm;
            nav2.Controls[0].Click += OpenEntryForm;

            nav3.Click += OpenExitForm;
            nav3.Controls[0].Click += OpenExitForm;

            mainPanel.Controls.Add(card1);
            mainPanel.Controls.Add(card2);
            mainPanel.Controls.Add(card3);

            mainPanel.Controls.Add(nav1);
            mainPanel.Controls.Add(nav2);
            mainPanel.Controls.Add(nav3);

            this.Controls.Add(mainPanel);
            this.Controls.Add(header);
            this.Controls.Add(sidebar);
        }

        // ================= EVENTS =================

        private void OpenStudentList(object sender, EventArgs e)
        {
            new StudentListForm().ShowDialog();
            LoadDashboardData();
        }

        private void OpenEntryForm(object sender, EventArgs e)
        {
            new EntryForm().ShowDialog();
            LoadDashboardData();
        }

        private void OpenExitForm(object sender, EventArgs e)
        {
            new ExitForm().ShowDialog();
            LoadDashboardData();
        }

        // ================= SIDEBAR BUTTON =================

        private Button CreateMenuButton(string text, int top)
        {
            Button btn = new Button();

            btn.Text = text;
            btn.Size = new Size(220, 50);
            btn.Location = new Point(20, top);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.ForeColor = Color.White;
            btn.BackColor = Color.FromArgb(15, 23, 42);

            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(37, 99, 235);
            };

            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(15, 23, 42);
            };

            return btn;
        }

        // ================= SMALL CARD =================

        private Panel CreateCard(string title, Point location, Color color)
        {
            Panel p = new Panel();

            p.Size = new Size(280, 140);
            p.Location = location;
            p.BackColor = color;

            Label t = new Label();
            t.Text = title;
            t.ForeColor = Color.White;
            t.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            t.Location = new Point(20, 20);
            t.AutoSize = true;

            Label v = new Label();
            v.Text = "0";
            v.ForeColor = Color.White;
            v.Font = new Font("Segoe UI", 32, FontStyle.Bold);
            v.Location = new Point(20, 60);
            v.AutoSize = true;

            p.Controls.Add(t);
            p.Controls.Add(v);

            return p;
        }

        // ================= BIG CARD =================

        private Panel CreateBigCard(string text, Point location, Color color)
        {
            Panel p = new Panel();

            p.Size = new Size(280, 170);
            p.Location = location;
            p.BackColor = color;
            p.Cursor = Cursors.Hand;

            p.MouseEnter += (s, e) =>
            {
                p.BackColor = ControlPaint.Light(color, 0.2f);
            };

            p.MouseLeave += (s, e) =>
            {
                p.BackColor = color;
            };

            Label lbl = new Label();
            lbl.Text = text;
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Cursor = Cursors.Hand;
            lbl.BackColor = Color.Transparent;

            p.Controls.Add(lbl);

            return p;
        }
    }
}