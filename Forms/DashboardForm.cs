using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using WindowsFormsApp1HostelEntryExitSystem.Services;
using WindowsFormsApp1HostelEntryExitSystem.Controls;

namespace WindowsFormsApp1HostelEntryExitSystem.Forms
{
    public class DashboardForm : Form
    {
        // ── Services & State ──────────────────────────────────────────────────
        private StudentService studentService = new StudentService();
        private string loggedInUser;

        // ── Layout panels ─────────────────────────────────────────────────────
        private Panel sidebar;
        private Panel header;
        private Panel mainPanel;

        // ── Stat labels (populated from DB) ───────────────────────────────────
        private Label lblTotalStudents;
        private Label lblInsideStudents;
        private Label lblOutsideStudents;

        // ── Active sidebar button tracker ─────────────────────────────────────
        private Button _activeNav;

        // ── Design Tokens ─────────────────────────────────────────────────────
        private static readonly Color ColSidebar = Color.FromArgb(13, 18, 38);
        private static readonly Color ColSidebarHov = Color.FromArgb(10, 132, 160);   // teal
        private static readonly Color ColPrimary = Color.FromArgb(10, 132, 160);
        private static readonly Color ColBackground = Color.FromArgb(236, 242, 247);
        private static readonly Color ColSurface = Color.White;
        private static readonly Color ColText = Color.FromArgb(28, 37, 48);
        private static readonly Color ColTextMuted = Color.FromArgb(110, 126, 145);
        private static readonly Color ColBorder = Color.FromArgb(210, 220, 230);

        // Stat-card accent colours
        private static readonly Color ColBlue = Color.FromArgb(59, 130, 246);
        private static readonly Color ColGreen = Color.FromArgb(16, 185, 129);
        private static readonly Color ColAmber = Color.FromArgb(245, 158, 11);

        // Nav-card accent colours
        private static readonly Color ColViolet = Color.FromArgb(99, 102, 241);
        private static readonly Color ColCyan = Color.FromArgb(6, 182, 212);
        private static readonly Color ColRed = Color.FromArgb(239, 68, 68);

        private static readonly Font FontSidebarTitle = new Font("Segoe UI", 13, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font FontSidebarBtn = new Font("Segoe UI", 10, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontWelcome = new Font("Segoe UI", 18, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font FontSection = new Font("Segoe UI", 11, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font FontStatLabel = new Font("Segoe UI", 10, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontStatValue = new Font("Segoe UI", 30, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font FontNavTitle = new Font("Segoe UI", 13, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font FontNavSub = new Font("Segoe UI", 9, FontStyle.Regular, GraphicsUnit.Point);

        // ── Constructor ───────────────────────────────────────────────────────
        public DashboardForm(string username)
        {
            loggedInUser = username;
            CreateDashboardUI();
            LoadDashboardData();
        }

        // ══════════════════════════════════════════════════════════════════════
        //  DATA
        // ══════════════════════════════════════════════════════════════════════
        private void LoadDashboardData()
        {
            lblTotalStudents.Text = studentService.GetTotalStudents().ToString();
            lblInsideStudents.Text = studentService.GetInsideStudents().ToString();
            lblOutsideStudents.Text = studentService.GetOutsideStudents().ToString();
        }

        // ══════════════════════════════════════════════════════════════════════
        //  UI CONSTRUCTION
        // ══════════════════════════════════════════════════════════════════════
        private void CreateDashboardUI()
        {
            this.Text = "Hostel Entry & Exit System – Dashboard";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = ColBackground;
            this.MinimumSize = new Size(1100, 680);
            this.Font = new Font("Segoe UI", 9, GraphicsUnit.Point);

            BuildSidebar();
            BuildHeader();
            BuildMainPanel();

            // Z-order matters: sidebar draws over Fill
            this.Controls.Add(mainPanel);
            this.Controls.Add(header);
            this.Controls.Add(sidebar);
        }

        // ── SIDEBAR ───────────────────────────────────────────────────────────
        private void BuildSidebar()
        {
            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 240,
                BackColor = ColSidebar
            };

            // Brand block
            Panel brand = new Panel
            {
                Size = new Size(240, 80),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(8, 12, 28)
            };

            // Teal vertical accent
            Panel brandAccent = new Panel
            {
                Size = new Size(4, 48),
                Location = new Point(20, 16),
                BackColor = ColPrimary
            };
            brand.Controls.Add(brandAccent);

            Label brandTitle = new Label
            {
                Text = "HOSTEL",
                Font = new Font("Segoe UI", 15, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(34, 14)
            };
            Label brandSub = new Label
            {
                Text = "Management System",
                Font = new Font("Segoe UI", 7, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                Location = new Point(34, 38)
            };
            brand.Controls.Add(brandTitle);
            brand.Controls.Add(brandSub);
            sidebar.Controls.Add(brand);

            // Section label
            Label navLabel = new Label
            {
                Text = "NAVIGATION",
                Font = new Font("Segoe UI", 7, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize = true,
                Location = new Point(20, 100)
            };
            sidebar.Controls.Add(navLabel);

            // Nav buttons
            Button btnStudents = CreateSidebarButton("  Manage Students", "👨‍🎓", 125);
            Button btnEntry = CreateSidebarButton("  Entry System", "➡", 178);
            Button btnExit = CreateSidebarButton("  Exit System", "⬅", 231);

            btnStudents.Click += OpenStudentList;
            btnEntry.Click += OpenEntryForm;
            btnExit.Click += OpenExitForm;

            sidebar.Controls.Add(btnStudents);
            sidebar.Controls.Add(btnEntry);
            sidebar.Controls.Add(btnExit);

            // Divider
            Panel divider = new Panel
            {
                Size = new Size(200, 1),
                Location = new Point(20, 295),
                BackColor = Color.FromArgb(30, 41, 59)
            };
            sidebar.Controls.Add(divider);

            // Logout at bottom
            Button btnLogout = CreateSidebarButton("  Logout", "🚪", 310);
            btnLogout.ForeColor = Color.FromArgb(252, 165, 165);   // soft red tint
            btnLogout.Click += (s, e) =>
            {
                if (MessageBox.Show(
                    "Are you sure you want to logout?",
                    "Confirm Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    new LoginForm().Show();
                    this.Hide();
                }
            };
            sidebar.Controls.Add(btnLogout);

            // Version footer fixed alignment using Bottom anchor
            Label ver = new Label
            {
                Text = "v1.0.0",
                Font = new Font("Segoe UI", 7, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoSize = true,
                Location = new Point(20, sidebar.Height - 30),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            sidebar.Controls.Add(ver);
        }

        private Button CreateSidebarButton(string text, string emoji, int top)
        {
            var btn = new Button
            {
                Text = emoji + text,
                Size = new Size(200, 44),
                Location = new Point(20, top),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(203, 213, 225),
                BackColor = Color.Transparent,
                Font = FontSidebarBtn,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(8, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(25, 35, 58);
            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(25, 35, 58);
                btn.ForeColor = Color.White;
            };
            btn.MouseLeave += (s, e) =>
            {
                if (_activeNav != btn)
                {
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = Color.FromArgb(203, 213, 225);
                }
            };
            return btn;
        }

        // ── HEADER ────────────────────────────────────────────────────────────
        private void BuildHeader()
        {
            header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = ColSurface
            };

            header.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColBorder, 1))
                    e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };

            Label welcome = new Label
            {
                Text = $"Welcome back, {loggedInUser} 👋",
                Font = FontWelcome,
                ForeColor = ColText,
                AutoSize = true,
                Location = new Point(24, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            header.Controls.Add(welcome);

            // Dynamically anchored to the right edge to avoid layout drift
            Label lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy"),
                Font = new Font("Segoe UI", 9, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = ColTextMuted,
                AutoSize = true,
                Location = new Point(header.Width - 280, 26),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            header.Controls.Add(lblDate);

            Button btnRefresh = new Button
            {
                Text = "⟳  Refresh",
                Size = new Size(100, 32),
                Location = new Point(header.Width - 124, 19),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = ColPrimary,
                BackColor = Color.FromArgb(232, 246, 249),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(180, 220, 230);
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.Click += (s, e) => LoadDashboardData();
            header.Controls.Add(btnRefresh);
        }

        // ── MAIN PANEL ────────────────────────────────────────────────────────
        private void BuildMainPanel()
        {
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColBackground,
                Padding = new Padding(28, 24, 28, 24),
                AutoScroll = true
            };

            // Main layout structural table splitting rows proportionally
            TableLayoutPanel outerLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 440,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Color.Transparent
            };
            outerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35f));  // Overview Header Label
            outerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150f)); // Stat Grid Row
            outerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45f));  // Quick Actions Header Label
            outerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 180f)); // Nav Grid Row
            mainPanel.Controls.Add(outerLayout);

            // 1. Section: Stats Header
            Label statsHeader = new Label
            {
                Text = "Overview",
                Font = FontSection,
                ForeColor = ColTextMuted,
                AutoSize = true,
                Margin = new Padding(0, 10, 0, 0)
            };
            outerLayout.Controls.Add(statsHeader, 0, 0);

            // Grid for Overview cards
            TableLayoutPanel statsGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0)
            };
            statsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            statsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            statsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            outerLayout.Controls.Add(statsGrid, 0, 1);

            Panel card1 = CreateStatCard("Total Students", "📚", ColBlue, out lblTotalStudents);
            Panel card2 = CreateStatCard("Inside Hostel", "🏠", ColGreen, out lblInsideStudents);
            Panel card3 = CreateStatCard("Outside Hostel", "🚶", ColAmber, out lblOutsideStudents);

            statsGrid.Controls.Add(card1, 0, 0);
            statsGrid.Controls.Add(card2, 1, 0);
            statsGrid.Controls.Add(card3, 2, 0);

            // 2. Section: Quick Actions Header
            Label actHeader = new Label
            {
                Text = "Quick Actions",
                Font = FontSection,
                ForeColor = ColTextMuted,
                AutoSize = true,
                Margin = new Padding(0, 20, 0, 0)
            };
            outerLayout.Controls.Add(actHeader, 0, 2);

            // Grid for Quick Action Nav Cards
            TableLayoutPanel navGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0)
            };
            navGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            navGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            navGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            outerLayout.Controls.Add(navGrid, 0, 3);

            Panel nav1 = CreateNavCard("Manage Students", "👨‍🎓", "Add, view and edit student records", ColViolet);
            Panel nav2 = CreateNavCard("Entry System", "➡", "Record student entry into hostel", ColCyan);
            Panel nav3 = CreateNavCard("Exit System", "⬅", "Record student exit from hostel", ColRed);

            nav1.Click += OpenStudentList;
            nav2.Click += OpenEntryForm;
            nav3.Click += OpenExitForm;

            foreach (Control c in nav1.Controls) c.Click += OpenStudentList;
            foreach (Control c in nav2.Controls) c.Click += OpenEntryForm;
            foreach (Control c in nav3.Controls) c.Click += OpenExitForm;

            navGrid.Controls.Add(nav1, 0, 0);
            navGrid.Controls.Add(nav2, 1, 0);
            navGrid.Controls.Add(nav3, 2, 0);
        }

        // ══════════════════════════════════════════════════════════════════════
        //  CARD FACTORIES
        // ══════════════════════════════════════════════════════════════════════

        // Small stat card (Overview row)
        private Panel CreateStatCard(string title, string emoji, Color accent, out Label valueLabel)
        {
            var card = new RoundedPanel(14)
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 16, 0),
                BackColor = ColSurface
            };

            Panel stripe = new Panel
            {
                Size = new Size(5, 130),
                Location = new Point(0, 0),
                BackColor = accent,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };
            card.Controls.Add(stripe);

            Label badge = new Label
            {
                Text = emoji,
                Font = new Font("Segoe UI", 22, GraphicsUnit.Point),
                AutoSize = true,
                Location = new Point(22, 14),
                BackColor = Color.Transparent
            };
            card.Controls.Add(badge);

            Label lbl = new Label
            {
                Text = title,
                Font = FontStatLabel,
                ForeColor = ColTextMuted,
                AutoSize = true,
                Location = new Point(22, 58),
                BackColor = Color.Transparent
            };
            card.Controls.Add(lbl);

            valueLabel = new Label
            {
                Text = "–",
                Font = FontStatValue,
                ForeColor = accent,
                AutoSize = true,
                Location = new Point(18, 74),
                BackColor = Color.Transparent
            };
            card.Controls.Add(valueLabel);

            return card;
        }

        // Large nav card (Quick Actions row)
        private Panel CreateNavCard(string title, string emoji, string subtitle, Color accent)
        {
            var card = new RoundedPanel(14)
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 16, 0),
                BackColor = ColSurface,
                Cursor = Cursors.Hand
            };

            Panel topBar = new Panel
            {
                Height = 5,
                Dock = DockStyle.Top,
                BackColor = accent
            };
            card.Controls.Add(topBar);

            Label eml = new Label
            {
                Text = emoji,
                Font = new Font("Segoe UI", 28, GraphicsUnit.Point),
                AutoSize = true,
                Location = new Point(20, 16),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            card.Controls.Add(eml);

            Label lbl = new Label
            {
                Text = title,
                Font = FontNavTitle,
                ForeColor = ColText,
                AutoSize = true,
                Location = new Point(20, 72),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            card.Controls.Add(lbl);

            Label sub = new Label
            {
                Text = subtitle,
                Font = FontNavSub,
                ForeColor = ColTextMuted,
                AutoSize = false,
                Size = new Size(200, 40),
                Location = new Point(20, 104),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            card.Controls.Add(sub);

            Label arrow = new Label
            {
                Text = "→",
                Font = new Font("Segoe UI", 14, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = accent,
                AutoSize = true,
                Location = new Point(card.Width - 35, 72),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            card.Controls.Add(arrow);

            Color hoverBg = Color.FromArgb(248, 250, 252);
            card.MouseEnter += (s, e) => card.BackColor = hoverBg;
            card.MouseLeave += (s, e) => card.BackColor = ColSurface;
            foreach (Control c in card.Controls)
            {
                c.MouseEnter += (s, e) => card.BackColor = hoverBg;
                c.MouseLeave += (s, e) => card.BackColor = ColSurface;
            }

            return card;
        }

        // ── EVENT HANDLERS ───────────────────────────────────────────────────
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
    }
}