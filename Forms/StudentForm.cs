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

        private TextBox txtRegNo;
        private TextBox txtName;
        private TextBox txtDepartment;
        private TextBox txtRoom;
        private TextBox txtPhone;

        private ComboBox cmbStatus;

        private Button btnSave;
        private Button btnCancel;

        public StudentForm()
        {
            InitializeUI();
        }

        public StudentForm(Student student)
        {
            editingStudent = student;
            InitializeUI();
            LoadStudentData();
        }

        // ================= UI =================
        private void InitializeUI()
        {
            this.Text = editingStudent == null ? "Add Student" : "Edit Student";
            this.Size = new Size(500, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Label title = new Label();
            title.Text = editingStudent == null ? "➕ Add Student" : "✏ Edit Student";
            title.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            title.Location = new Point(140, 20);
            title.AutoSize = true;

            txtRegNo = CreateBox("Registration No", 80);
            txtName = CreateBox("Student Name", 150);
            txtDepartment = CreateBox("Department", 220);
            txtRoom = CreateBox("Room No", 290);
            txtPhone = CreateBox("Phone No", 360);

            cmbStatus = new ComboBox();
            cmbStatus.Items.Add("Inside");
            cmbStatus.Items.Add("Outside");
            cmbStatus.SelectedIndex = 0;
            cmbStatus.Location = new Point(50, 430);
            cmbStatus.Size = new Size(380, 30);

            btnSave = new Button();
            btnSave.Text = "💾 Save";
            btnSave.Size = new Size(150, 40);
            btnSave.Location = new Point(80, 490);
            btnSave.BackColor = Color.SeaGreen;
            btnSave.ForeColor = Color.White;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button();
            btnCancel.Text = "❌ Cancel";
            btnCancel.Size = new Size(150, 40);
            btnCancel.Location = new Point(250, 490);
            btnCancel.BackColor = Color.Crimson;
            btnCancel.ForeColor = Color.White;
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.Add(title);
            this.Controls.Add(txtRegNo);
            this.Controls.Add(txtName);
            this.Controls.Add(txtDepartment);
            this.Controls.Add(txtRoom);
            this.Controls.Add(txtPhone);
            this.Controls.Add(cmbStatus);
            this.Controls.Add(btnSave);
            this.Controls.Add(btnCancel);
        }

        // ================= FIXED TEXTBOX (NO PlaceholderText) =================
        private TextBox CreateBox(string placeholder, int top)
        {
            TextBox txt = new TextBox();

            txt.Text = placeholder;
            txt.ForeColor = Color.Gray;

            txt.Location = new Point(50, top);
            txt.Size = new Size(380, 30);
            txt.Font = new Font("Segoe UI", 10);

            txt.Enter += (s, e) =>
            {
                if (txt.Text == placeholder)
                {
                    txt.Text = "";
                    txt.ForeColor = Color.Black;
                }
            };

            txt.Leave += (s, e) =>
            {
                if (txt.Text == "")
                {
                    txt.Text = placeholder;
                    txt.ForeColor = Color.Gray;
                }
            };

            return txt;
        }

        // ================= LOAD DATA =================
        private void LoadStudentData()
        {
            if (editingStudent == null) return;

            txtRegNo.Text = editingStudent.RegistrationNo;
            txtRegNo.ForeColor = Color.Black;

            txtName.Text = editingStudent.StudentName;
            txtName.ForeColor = Color.Black;

            txtDepartment.Text = editingStudent.Department;
            txtDepartment.ForeColor = Color.Black;

            txtRoom.Text = editingStudent.RoomNo;
            txtRoom.ForeColor = Color.Black;

            txtPhone.Text = editingStudent.PhoneNo;
            txtPhone.ForeColor = Color.Black;

            cmbStatus.SelectedItem = editingStudent.Status;
        }

        // ================= SAVE =================
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!IsValid(txtRegNo, "Registration No") ||
                !IsValid(txtName, "Student Name"))
            {
                MessageBox.Show("Please fill required fields!");
                return;
            }

            Student student = new Student
            {
                RegistrationNo = GetValue(txtRegNo, "Registration No"),
                StudentName = GetValue(txtName, "Student Name"),
                Department = GetValue(txtDepartment, "Department"),
                RoomNo = GetValue(txtRoom, "Room No"),
                PhoneNo = GetValue(txtPhone, "Phone No"),
                Status = cmbStatus.SelectedItem.ToString()
            };

            if (editingStudent != null)
            {
                student.StudentId = editingStudent.StudentId;
                service.UpdateStudent(student);
                MessageBox.Show("Student Updated Successfully!");
            }
            else
            {
                bool ok = service.AddStudent(student);

                if (!ok)
                {
                    MessageBox.Show("Registration No already exists!");
                    return;
                }

                MessageBox.Show("Student Added Successfully!");
            }

            this.Close();
        }

        // ================= HELPERS =================
        private bool IsValid(TextBox txt, string placeholder)
        {
            return !(txt.Text == "" || txt.Text == placeholder);
        }

        private string GetValue(TextBox txt, string placeholder)
        {
            return txt.Text == placeholder ? "" : txt.Text;
        }
    }
}