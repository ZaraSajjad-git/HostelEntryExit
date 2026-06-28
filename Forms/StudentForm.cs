using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1HostelEntryExitSystem.Models;
using WindowsFormsApp1HostelEntryExitSystem.Services;

namespace WindowsFormsApp1HostelEntryExitSystem.Forms
{
    public class StudentForm : Form
    {
        private StudentService service = new StudentService();
        private Student editingStudent;

        private TextBox txtRegNo, txtName, txtDepartment, txtRoom, txtPhone;
        private ComboBox cmbStatus;
        private Button btnSave, btnCancel;

        // ── Teal Blue Uniform Design Tokens ───────────────────────────────────
        private static readonly Color ColPrimary = Color.FromArgb(10, 132, 160); // Pure Teal Blue
        private static readonly Color ColPrimaryDark = Color.FromArgb(6, 100, 124); // Dark Teal Blue
        private static readonly Color ColPrimaryLight = Color.FromArgb(210, 240, 245);
        private static readonly Color ColBackground = Color.FromArgb(245, 247, 250);
        private static readonly Color ColSurface = Color.White;
        private static readonly Color ColBorder = Color.FromArgb(204, 214, 224);
        private static readonly Color ColText = Color.FromArgb(33, 43, 54);
        private static readonly Color ColTextMuted = Color.FromArgb(115, 128, 142);
        private static readonly Color ColRequired = Color.FromArgb(225, 29, 72);

        private static readonly Color ColCancelBtn = Color.FromArgb(226, 232, 240);
        private static readonly Color ColCancelHover = Color.FromArgb(203, 213, 225);

        private static readonly Font FontTitle = new Font("Segoe UI Semibold", 15, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font FontSub = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontLabel = new Font("Segoe UI Semibold", 10, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font FontInput = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontButton = new Font("Segoe UI Semibold", 10, FontStyle.Bold, GraphicsUnit.Point);

        public StudentForm() { InitializeUI(); }
        public StudentForm(Student student) { editingStudent = student; InitializeUI(); LoadStudentData(); }

        private void InitializeUI()
        {
            bool isEdit = editingStudent != null;

            this.Text = isEdit ? "Edit Student Record" : "Register New Student";
            this.Size = new Size(540, 700);
            this.MinimumSize = new Size(540, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColBackground;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;

            Panel topBar = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = ColPrimary }; // Exact Teal Blue Header
            Label lblTitle = new Label { Text = isEdit ? "✎  Edit Student Details" : "＋  Add New Student", Font = FontTitle, ForeColor = Color.White, AutoSize = true, Location = new Point(24, 16) };
            Label lblSub = new Label { Text = isEdit ? "Modify database entries securely." : "Create a clean database record footprint.", Font = FontSub, ForeColor = ColPrimaryLight, AutoSize = true, Location = new Point(25, 46) };
            topBar.Controls.Add(lblTitle); topBar.Controls.Add(lblSub);
            this.Controls.Add(topBar);

            Panel mainBody = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24), BackColor = Color.Transparent };
            this.Controls.Add(mainBody);
            topBar.SendToBack(); mainBody.BringToFront();

            Panel contentCard = new Panel { Dock = DockStyle.Fill, BackColor = ColSurface, Padding = new Padding(24, 20, 24, 20) };
            contentCard.Paint += (s, e) => { using (var pen = new Pen(ColBorder, 1)) e.Graphics.DrawRectangle(pen, 0, 0, contentCard.Width - 1, contentCard.Height - 1); };
            mainBody.Controls.Add(contentCard);

            Panel actionDeck = new Panel { Dock = DockStyle.Bottom, Height = 54, BackColor = Color.Transparent, Padding = new Padding(0, 10, 0, 0) };
            contentCard.Controls.Add(actionDeck);

            TableLayoutPanel buttonGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            buttonGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            buttonGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            actionDeck.Controls.Add(buttonGrid);

            // Both Save and Update use the exact premium matching Teal Color tokens
            btnSave = MakeActionButton(isEdit ? "✎  Update Details" : "＋  Save Registration", ColPrimary, ColPrimaryDark, Color.White, new Padding(0, 0, 8, 0));
            btnCancel = MakeActionButton("✕  Cancel Action", ColCancelBtn, ColCancelHover, ColText, new Padding(8, 0, 0, 0));

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.Close();
            buttonGrid.Controls.Add(btnSave, 0, 0);
            buttonGrid.Controls.Add(btnCancel, 1, 0);

            TableLayoutPanel fieldsGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 12, BackColor = Color.Transparent, AutoScroll = true };
            fieldsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            contentCard.Controls.Add(fieldsGrid);
            fieldsGrid.BringToFront();

            fieldsGrid.Controls.Add(MakeGridLabel("Registration No", true));
            txtRegNo = MakeGridTextBox("e.g. 2024-CS-001"); fieldsGrid.Controls.Add(txtRegNo);

            fieldsGrid.Controls.Add(MakeGridLabel("Student Name", true));
            txtName = MakeGridTextBox("Full name"); fieldsGrid.Controls.Add(txtName);

            fieldsGrid.Controls.Add(MakeGridLabel("Department", false));
            txtDepartment = MakeGridTextBox("e.g. Computer Science"); fieldsGrid.Controls.Add(txtDepartment);

            fieldsGrid.Controls.Add(MakeGridLabel("Room No", false));
            txtRoom = MakeGridTextBox("e.g. A-204"); fieldsGrid.Controls.Add(txtRoom);

            fieldsGrid.Controls.Add(MakeGridLabel("Phone No", false));
            txtPhone = MakeGridTextBox("e.g. 03001234567"); fieldsGrid.Controls.Add(txtPhone);

            fieldsGrid.Controls.Add(MakeGridLabel("Current Status", false));
            cmbStatus = new ComboBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, Height = 36, Font = FontInput, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(250, 252, 254), FlatStyle = FlatStyle.Flat, Margin = new Padding(0, 4, 0, 14) };
            cmbStatus.Items.AddRange(new object[] { "Inside", "Outside" }); cmbStatus.SelectedIndex = 0;
            fieldsGrid.Controls.Add(cmbStatus);
        }

        private Panel MakeGridLabel(string labelText, bool isRequired)
        {
            Panel container = new Panel { Height = 22, Anchor = AnchorStyles.Left | AnchorStyles.Right, Margin = new Padding(0), BackColor = Color.Transparent };
            Label lbl = new Label { Text = labelText, Font = FontLabel, ForeColor = ColText, AutoSize = true, Location = new Point(0, 2) };
            container.Controls.Add(lbl);
            if (isRequired) { Label star = new Label { Text = " *", Font = FontLabel, ForeColor = ColRequired, AutoSize = true, Location = new Point(lbl.PreferredWidth, 2) }; container.Controls.Add(star); }
            return container;
        }

        private TextBox MakeGridTextBox(string placeholder)
        {
            TextBox tb = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, Font = FontInput, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(250, 252, 254), ForeColor = ColTextMuted, Text = placeholder, Margin = new Padding(0, 4, 0, 14) };
            tb.GotFocus += (s, e) => { if (tb.Text == placeholder) { tb.Text = ""; tb.ForeColor = ColText; } tb.BackColor = Color.White; };
            tb.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = placeholder; tb.ForeColor = ColTextMuted; } tb.BackColor = Color.FromArgb(250, 252, 254); };
            return tb;
        }

        private static Button MakeActionButton(string text, Color bg, Color hover, Color fg, Padding margin)
        {
            Button btn = new Button { Text = text, Dock = DockStyle.Fill, Font = FontButton, ForeColor = fg, BackColor = bg, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Margin = margin, TextAlign = ContentAlignment.MiddleCenter };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = hover;
            btn.MouseLeave += (s, e) => btn.BackColor = bg;
            return btn;
        }

        private void LoadStudentData()
        {
            if (editingStudent == null) return;
            SetField(txtRegNo, editingStudent.RegistrationNo);
            SetField(txtName, editingStudent.StudentName);
            SetField(txtDepartment, editingStudent.Department);
            SetField(txtRoom, editingStudent.RoomNo);
            SetField(txtPhone, editingStudent.PhoneNo);
            cmbStatus.SelectedItem = editingStudent.Status;
        }

        private static void SetField(TextBox tb, string value) { tb.Text = value ?? ""; tb.ForeColor = ColText; tb.BackColor = Color.White; }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!IsValid(txtRegNo, "e.g. 2024-CS-001") || !IsValid(txtName, "Full name"))
            {
                MessageBox.Show("Please fill required fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student student = new Student
            {
                RegistrationNo = GetValue(txtRegNo, "e.g. 2024-CS-001"),
                StudentName = GetValue(txtName, "Full name"),
                Department = GetValue(txtDepartment, "e.g. Computer Science"),
                RoomNo = GetValue(txtRoom, "e.g. A-204"),
                PhoneNo = GetValue(txtPhone, "e.g. 03001234567"),
                Status = cmbStatus.SelectedItem.ToString()
            };

            if (editingStudent != null)
            {
                student.StudentId = editingStudent.StudentId;
                service.UpdateStudent(student);
                MessageBox.Show("Student Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                bool ok = service.AddStudent(student);
                if (!ok) { MessageBox.Show("Registration No already exists!", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                MessageBox.Show("Student Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            this.Close();
        }

        private static bool IsValid(TextBox txt, string placeholder) => !(txt.Text == "" || txt.Text == placeholder);
        private static string GetValue(TextBox txt, string placeholder) => txt.Text == placeholder ? "" : txt.Text;
    }
}