using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using WindowsFormsApp1HostelEntryExitSystem.Services;
using WindowsFormsApp1HostelEntryExitSystem.Models;

namespace WindowsFormsApp1HostelEntryExitSystem.Forms
{
    #region ── Theme Colors ──────────────────────────────────────────────────
    internal static class Theme
    {
        // Backgrounds
        public static readonly Color BgPage = Color.FromArgb(10, 8, 20);   // darkest bg
        public static readonly Color BgPanel = Color.FromArgb(20, 16, 36);   // panel fill
        public static readonly Color BgInput = Color.FromArgb(28, 22, 48);   // textbox / search bg
        // Borders
        public static readonly Color BorderPanel = Color.FromArgb(80, 55, 130);
        public static readonly Color BorderInput = Color.FromArgb(100, 70, 160);
        // Text — all bright and readable
        public static readonly Color TextPrimary = Color.FromArgb(240, 236, 255); // #f0ecff  pure near-white
        public static readonly Color TextLabel = Color.FromArgb(226, 217, 243); // #e2d9f3  bright lavender
        public static readonly Color TextMeta = Color.FromArgb(180, 160, 220); // meta titles — readable
        public static readonly Color TextMuted = Color.FromArgb(140, 120, 185); // subtitles
        public static readonly Color TextEyebrow = Color.FromArgb(192, 132, 252); // #c084fc lavender
        // Accents
        public static readonly Color Violet1 = Color.FromArgb(168, 85, 247);
        public static readonly Color Violet2 = Color.FromArgb(124, 58, 237);
        public static readonly Color Pink1 = Color.FromArgb(232, 121, 160);
        public static readonly Color Pink2 = Color.FromArgb(192, 82, 126);
        public static readonly Color GhostBg1 = Color.FromArgb(45, 34, 72);
        public static readonly Color GhostBg2 = Color.FromArgb(60, 46, 95);
        // Status
        public static readonly Color GreenFg = Color.FromArgb(52, 211, 153);
        public static readonly Color GreenBg = Color.FromArgb(16, 48, 36);
        public static readonly Color GreenBorder = Color.FromArgb(30, 90, 65);
        public static readonly Color RedFg = Color.FromArgb(248, 113, 113);
        public static readonly Color RedBg = Color.FromArgb(55, 16, 22);
        public static readonly Color RedBorder = Color.FromArgb(95, 30, 35);
    }
    #endregion

    #region ── Custom Controls ───────────────────────────────────────────────

    public class FluentPanel : Panel
    {
        public Color FillColor { get; set; } = Theme.BgPanel;
        public Color BorderColor { get; set; } = Theme.BorderPanel;
        public int BorderThickness { get; set; } = 1;
        private readonly int _r = 12;

        public FluentPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (Width > 0 && Height > 0)
                using (var gp = ExitForm.RoundRect(new Rectangle(0, 0, Width, Height), _r))
                    Region = new Region(gp);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (FillColor != Color.Transparent)
                using (var gp = ExitForm.RoundRect(rect, _r))
                using (var br = new SolidBrush(FillColor))
                    e.Graphics.FillPath(br, gp);
            if (BorderThickness > 0)
                using (var gp = ExitForm.RoundRect(rect, _r))
                using (var pen = new Pen(BorderColor, BorderThickness))
                    e.Graphics.DrawPath(pen, gp);
            base.OnPaint(e);
        }
    }

    public class FluentButton : Button
    {
        public Color Color1 { get; set; } = Theme.Violet1;
        public Color Color2 { get; set; } = Theme.Violet2;
        public Color HoverColor1 { get; set; } = Color.FromArgb(185, 110, 255);
        public Color HoverColor2 { get; set; } = Color.FromArgb(145, 75, 255);
        public Color PressedColor1 { get; set; } = Color.FromArgb(100, 40, 200);
        public Color PressedColor2 { get; set; } = Color.FromArgb(80, 25, 160);

        private enum BtnState { Normal, Hover, Pressed }
        private BtnState _state = BtnState.Normal;
        private readonly int _r = 9;

        public FluentButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            ForeColor = Color.White;
            Font = new Font("Segoe UI Semibold", 9.5F);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _state = BtnState.Hover; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _state = BtnState.Normal; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _state = BtnState.Pressed; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _state = BtnState.Hover; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);

            Color c1 = _state == BtnState.Pressed ? PressedColor1 :
                       _state == BtnState.Hover ? HoverColor1 : Color1;
            Color c2 = _state == BtnState.Pressed ? PressedColor2 :
                       _state == BtnState.Hover ? HoverColor2 : Color2;

            using (var gp = ExitForm.RoundRect(rect, _r))
            using (var br = new LinearGradientBrush(rect, c1, c2, LinearGradientMode.Horizontal))
                e.Graphics.FillPath(br, gp);

            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using (var br = new SolidBrush(ForeColor))
                e.Graphics.DrawString(Text, Font, br, rect, sf);
        }
    }

    public class StatusBadge : Label
    {
        public bool IsInside { get; private set; } = true;

        public StatusBadge()
        {
            AutoSize = false;
            Size = new Size(120, 30);
            TextAlign = ContentAlignment.MiddleCenter;
            Font = new Font("Segoe UI Semibold", 9F);
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
        }

        public void SetStatus(bool inside) { IsInside = inside; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color fg = IsInside ? Theme.GreenFg : Theme.RedFg;
            Color bg = IsInside ? Theme.GreenBg : Theme.RedBg;
            Color bdr = IsInside ? Theme.GreenBorder : Theme.RedBorder;
            string txt = IsInside ? "● INSIDE" : "● OUTSIDE";
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using (var gp = ExitForm.RoundRect(rect, Height / 2))
            using (var br = new SolidBrush(bg))
                e.Graphics.FillPath(br, gp);
            using (var gp = ExitForm.RoundRect(rect, Height / 2))
            using (var pen = new Pen(bdr, 1f))
                e.Graphics.DrawPath(pen, gp);

            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using (var br = new SolidBrush(fg))
                e.Graphics.DrawString(txt, Font, br, rect, sf);
        }
    }

    #endregion

    public class ExitForm : Form
    {
        private readonly StudentService _studentService = new StudentService();
        private Student _currentStudent = null;

        // Panels
        private FluentPanel pnlHeader;
        private FluentPanel pnlLookup;
        private FluentPanel pnlCard;
        private FluentPanel pnlInputs;
        private FluentPanel pnlActions;
        private FluentPanel pnlSearchBox;

        // Header
        private Label lblEyebrow;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel pnlAccentLine;

        // Lookup
        private Label lblRegLabel;
        private Label lblSearchIcon;
        private TextBox txtRegNo;
        private FluentButton btnVerify;

        // Student card
        private Panel pnlAvatar;
        private Label lblNameVal;
        private Label lblDeptVal;
        private Label lblRoomVal;
        private StatusBadge lblStatus;

        // Exit inputs
        private Label lblReasonLbl;
        private TextBox txtReason;
        private Label lblReturnLbl;
        private DateTimePicker dtReturn;

        // Action buttons
        private FluentButton btnExit;
        private FluentButton btnCancel;

        // Main layout
        private TableLayoutPanel tblMain;

        public ExitForm() => InitializeUI();

        public static GraphicsPath RoundRect(Rectangle b, int r)
        {
            int d = Math.Max(1, Math.Min(r * 2, Math.Min(b.Width, b.Height)));
            var p = new GraphicsPath();
            p.AddArc(b.X, b.Y, d, d, 180, 90);
            p.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            p.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private void InitializeUI()
        {
            Text = "Hostel Administration — Entry & Exit Management";
            Size = new Size(850, 850); // Slightly increased for perfect spacing
            MinimumSize = new Size(700, 780);
            BackColor = Theme.BgPage;
            ForeColor = Theme.TextPrimary;
            Font = new Font("Segoe UI", 9.5F);
            StartPosition = FormStartPosition.CenterScreen;

            tblMain = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Color.Transparent,
                Padding = new Padding(28, 22, 28, 18),
            };
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 95F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));  // Increased for padding room
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 240F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));

            Controls.Add(tblMain);

            BuildHeader();
            BuildLookupRow();
            BuildStudentCard();
            BuildExitInputs();
            BuildActions();
        }

        private void BuildHeader()
        {
            pnlHeader = new FluentPanel
            {
                Dock = DockStyle.Fill,
                FillColor = Color.Transparent,
                BorderThickness = 0,
                Margin = new Padding(0, 0, 0, 6),
            };

            lblEyebrow = new Label
            {
                Text = "HOSTEL ADMINISTRATION SYSTEM",
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Theme.TextEyebrow,
                AutoSize = true,
                Location = new Point(4, 2),
            };

            lblTitle = new Label
            {
                Text = "ENTRY & EXIT MANAGEMENT",
                Font = new Font("Segoe UI Black", 16F, FontStyle.Bold),
                ForeColor = Theme.TextPrimary,
                AutoSize = true,
                Location = new Point(4, 20),
            };

            lblSubtitle = new Label
            {
                Text = "Verify student identities and record outbound facility transactions securely.",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Theme.TextMuted,
                AutoSize = true,
                Location = new Point(4, 50),
            };

            pnlAccentLine = new Panel
            {
                Size = new Size(60, 3),
                Location = new Point(4, 72),
            };
            pnlAccentLine.Paint += (s, e) =>
            {
                using (var br = new LinearGradientBrush(pnlAccentLine.ClientRectangle,
                    Theme.Pink1, Theme.Violet1, LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(br, pnlAccentLine.ClientRectangle);
            };

            pnlHeader.Controls.AddRange(new Control[] { lblEyebrow, lblTitle, lblSubtitle, pnlAccentLine });
            tblMain.Controls.Add(pnlHeader, 0, 0);
        }

        private void BuildLookupRow()
        {
            pnlLookup = new FluentPanel
            {
                Dock = DockStyle.Fill,
                FillColor = Theme.BgPanel,
                BorderColor = Theme.BorderPanel,
                Margin = new Padding(0, 0, 0, 8),
            };

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.Transparent,
                Padding = new Padding(18, 0, 18, 0),
            };

            // ✅ FIX: Label column ko 140px fix kiya taake layout clean rahe
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));

            lblRegLabel = new Label
            {
                Text = "Registration No:",
                Font = new Font("Segoe UI Semibold", 10.5F),
                ForeColor = Theme.TextLabel,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            // ✅ FIX: Margins proper kiye taake search box piche na dhabe ya overlap na kare
            pnlSearchBox = new FluentPanel
            {
                Dock = DockStyle.Fill,
                FillColor = Theme.BgInput,
                BorderColor = Theme.BorderInput,
                BorderThickness = 1,
                Margin = new Padding(10, 18, 12, 18),
            };

            lblSearchIcon = new Label
            {
                Text = "🔍",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Theme.TextEyebrow,
                Size = new Size(26, 20),
                Location = new Point(12, 14),
                BackColor = Color.Transparent,
            };

            txtRegNo = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = Theme.BgInput,
                ForeColor = Theme.TextPrimary,
                Font = new Font("Segoe UI", 11F),
                Location = new Point(42, 12),
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
            };
            txtRegNo.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnVerify_Click(s, e); };

            pnlSearchBox.Controls.Add(lblSearchIcon);
            pnlSearchBox.Controls.Add(txtRegNo);

            pnlSearchBox.SizeChanged += (s, e) =>
                txtRegNo.Width = Math.Max(10, pnlSearchBox.Width - 54);

            btnVerify = new FluentButton
            {
                Text = "Verify Identity",
                Color1 = Theme.Violet1,
                Color2 = Theme.Violet2,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 18, 0, 18),
            };
            btnVerify.Click += BtnVerify_Click;

            tbl.Controls.Add(lblRegLabel, 0, 0);
            tbl.Controls.Add(pnlSearchBox, 1, 0);
            tbl.Controls.Add(btnVerify, 2, 0);
            pnlLookup.Controls.Add(tbl);
            tblMain.Controls.Add(pnlLookup, 0, 1);
        }

        private void BuildStudentCard()
        {
            pnlCard = new FluentPanel
            {
                Dock = DockStyle.Fill,
                FillColor = Theme.BgPanel,
                BorderColor = Theme.BorderPanel,
                Padding = new Padding(24, 14, 24, 14),
                Margin = new Padding(0, 0, 0, 8),
            };

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 108F));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var avatarWrap = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            pnlAvatar = new Panel { Size = new Size(84, 84), BackColor = Color.Transparent };
            pnlAvatar.Paint += PaintAvatar;
            avatarWrap.Controls.Add(pnlAvatar);
            pnlAvatar.Location = new Point(0, 12);
            avatarWrap.Resize += (s, e) =>
                pnlAvatar.Location = new Point((avatarWrap.Width - pnlAvatar.Width) / 2, 12);

            var meta = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                BackColor = Color.Transparent,
                Padding = new Padding(14, 0, 0, 0),
            };
            meta.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            meta.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            meta.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            meta.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            meta.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));

            meta.Controls.Add(MakeCaption("STUDENT PROFILE", Theme.TextEyebrow), 0, 0);

            lblNameVal = MakeValueLabel("— — —");
            lblDeptVal = MakeValueLabel("— — —");
            lblRoomVal = MakeValueLabel("— — —");
            lblStatus = new StatusBadge { Margin = new Padding(0, 3, 0, 0) };
            lblStatus.SetStatus(true);

            meta.Controls.Add(MakeMetaGroup("STUDENT NAME", lblNameVal), 0, 1);
            meta.Controls.Add(MakeMetaGroup("ACADEMIC DEPARTMENT", lblDeptVal), 0, 2);
            meta.Controls.Add(MakeMetaGroup("ASSIGNED ROOM", lblRoomVal), 0, 3);
            meta.Controls.Add(MakeMetaGroup("CURRENT STATUS", lblStatus), 0, 4);

            tbl.Controls.Add(avatarWrap, 0, 0);
            tbl.Controls.Add(meta, 1, 0);
            pnlCard.Controls.Add(tbl);
            tblMain.Controls.Add(pnlCard, 0, 2);
        }

        private void BuildExitInputs()
        {
            pnlInputs = new FluentPanel
            {
                Dock = DockStyle.Fill,
                FillColor = Theme.BgPanel,
                BorderColor = Theme.BorderPanel,
                Padding = new Padding(24, 14, 24, 14),
                Margin = new Padding(0, 0, 0, 8),
                Enabled = false,
            };

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.Transparent,
            };
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            tbl.Controls.Add(MakeCaption("EXIT DETAILS", Theme.TextEyebrow), 0, 0);

            // Reason row
            var rowReason = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
            };
            rowReason.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
            rowReason.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            lblReasonLbl = new Label
            {
                Text = "Reason for Exit:",
                Font = new Font("Segoe UI Semibold", 10.5F),
                ForeColor = Theme.TextLabel,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
            };
            txtReason = new TextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.BgInput,
                ForeColor = Theme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10.5F),
                Margin = new Padding(0, 10, 0, 10),
            };

            rowReason.Controls.Add(lblReasonLbl, 0, 0);
            rowReason.Controls.Add(txtReason, 1, 0);
            tbl.Controls.Add(rowReason, 0, 1);

            // Return date row
            var rowReturn = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
            };
            rowReturn.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
            rowReturn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            lblReturnLbl = new Label
            {
                Text = "Expected Return:",
                Font = new Font("Segoe UI Semibold", 10.5F),
                ForeColor = Theme.TextLabel,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            dtReturn = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 10.5F),
                Margin = new Padding(0, 10, 0, 10),
                Value = DateTime.Now.AddDays(1),
                CalendarMonthBackground = Theme.BgInput,
                CalendarForeColor = Theme.TextPrimary,
                CalendarTitleBackColor = Theme.BgPanel,
                CalendarTitleForeColor = Theme.TextLabel,
                CalendarTrailingForeColor = Theme.TextMuted,
            };

            rowReturn.Controls.Add(lblReturnLbl, 0, 0);
            rowReturn.Controls.Add(dtReturn, 1, 0);
            tbl.Controls.Add(rowReturn, 0, 2);

            pnlInputs.Controls.Add(tbl);
            tblMain.Controls.Add(pnlInputs, 0, 3);
        }

        private void BuildActions()
        {
            pnlActions = new FluentPanel
            {
                Dock = DockStyle.Fill,
                FillColor = Color.Transparent,
                BorderThickness = 0,
            };

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
            };

            btnExit = new FluentButton
            {
                Text = "Authorize Exit",
                Color1 = Theme.Pink1,
                Color2 = Theme.Pink2,
                Size = new Size(158, 44),
                Margin = new Padding(0, 12, 0, 12),
            };
            btnExit.Click += BtnExit_Click;

            btnCancel = new FluentButton
            {
                Text = "Cancel",
                Color1 = Theme.GhostBg1,
                Color2 = Theme.GhostBg2,
                Size = new Size(112, 44),
                Margin = new Padding(0, 12, 12, 12),
            };
            btnCancel.Click += (s, e) => Close();

            flow.Controls.Add(btnExit);
            flow.Controls.Add(btnCancel);
            pnlActions.Controls.Add(flow);
            tblMain.Controls.Add(pnlActions, 0, 4);
        }

        private void PaintAvatar(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var r = pnlAvatar.ClientRectangle;
            using (var path = RoundRect(r, 16))
            {
                using (var br = new SolidBrush(Theme.BgInput))
                    e.Graphics.FillPath(br, path);
                using (var pen = new Pen(Theme.BorderInput, 1))
                    e.Graphics.DrawPath(pen, path);
            }

            // Draw a generic user glyph inside avatar
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using (var br = new SolidBrush(Theme.TextMeta))
                e.Graphics.DrawString("👤", new Font("Segoe UI", 28F), br, r, sf);
        }

        private Label MakeCaption(string text, Color color) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            ForeColor = color,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4)
        };

        private Label MakeValueLabel(string text) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold),
            ForeColor = Theme.TextPrimary,
            AutoSize = true
        };

        private TableLayoutPanel MakeMetaGroup(string title, Control valueCtrl)
        {
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Color.Transparent };
            t.RowStyles.Add(new RowStyle(SizeType.Absolute, 16F));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var lbl = new Label { Text = title, Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), ForeColor = Theme.TextMuted, AutoSize = true };
            t.Controls.Add(lbl, 0, 0);
            t.Controls.Add(valueCtrl, 0, 1);
            return t;
        }

        private void BtnVerify_Click(object sender, EventArgs e)
        {
            string reg = txtRegNo.Text.Trim();
            if (string.IsNullOrEmpty(reg))
            {
                MessageBox.Show("Please enter a registration number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _currentStudent = _studentService.GetStudentByRegistrationNo(reg);
                if (_currentStudent != null)
                {
                    lblNameVal.Text = _currentStudent.StudentName;
                    lblDeptVal.Text = _currentStudent.Department;
                    lblRoomVal.Text = _currentStudent.RoomNo;

                    bool inside = _currentStudent.Status == "Inside";
                    lblStatus.SetStatus(inside);

                    if (!inside)
                    {
                        pnlInputs.Enabled = false;
                        MessageBox.Show($"Student ({_currentStudent.StudentName}) is ALREADY REGISTERED AS OUTSIDE.", "Action Invalid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        pnlInputs.Enabled = true;
                    }
                }
                else
                {
                    MessageBox.Show("No student found with this Registration Number.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearCard();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            if (_currentStudent == null || lblNameVal.Text == "— — —")
            {
                MessageBox.Show("Please verify a student before authorizing exit.", "No Student Loaded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string reason = txtReason.Text.Trim();
            if (string.IsNullOrEmpty(reason))
            {
                MessageBox.Show("Please enter a valid reason for leaving.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var record = new ExitRecord
                {
                    StudentId = _currentStudent.StudentId,
                    ExitDateTime = DateTime.Now,
                    Reason = reason,
                    ExpectedReturn = dtReturn.Value,
                };
                bool saved = _studentService.AddExitRecord(record);
                if (saved)
                {
                    _currentStudent.Status = "Outside";
                    _studentService.UpdateStudent(_currentStudent);
                    lblStatus.SetStatus(false);
                    pnlInputs.Enabled = false;
                    MessageBox.Show("Exit transaction recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearCard();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Transaction Failed: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearCard()
        {
            _currentStudent = null;
            lblNameVal.Text = "— — —";
            lblDeptVal.Text = "— — —";
            lblRoomVal.Text = "— — —";
            lblStatus.SetStatus(true);
            txtReason.Clear();
            dtReturn.Value = DateTime.Now.AddDays(1);
            pnlInputs.Enabled = false;
        }
    }
}