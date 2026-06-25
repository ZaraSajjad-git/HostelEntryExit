using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp1HostelEntryExitSystem.Models;
using WindowsFormsApp1HostelEntryExitSystem.Data;

namespace WindowsFormsApp1HostelEntryExitSystem.Forms
{
    public class ExitForm : Form
    {
        private HostelDbContext db = new HostelDbContext();

        private TextBox txtRegNo;
        private TextBox txtReason;
        private DateTimePicker dtpReturn;
        private Button btnExit;

        public ExitForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Student Exit";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Label title = new Label();
            title.Text = "Student Exit System";
            title.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            title.AutoSize = true;
            title.Location = new Point(120, 20);

            // Registration No
            Label lblReg = new Label();
            lblReg.Text = "Registration No";
            lblReg.Location = new Point(50, 80);
            lblReg.AutoSize = true;
            lblReg.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            txtRegNo = new TextBox();
            txtRegNo.Size = new Size(350, 30);
            txtRegNo.Location = new Point(50, 105);

            // Reason
            Label lblReason = new Label();
            lblReason.Text = "Reason";
            lblReason.Location = new Point(50, 150);
            lblReason.AutoSize = true;
            lblReason.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            txtReason = new TextBox();
            txtReason.Size = new Size(350, 30);
            txtReason.Location = new Point(50, 175);

            // Expected Return
            Label lblReturn = new Label();
            lblReturn.Text = "Expected Return";
            lblReturn.Location = new Point(50, 220);
            lblReturn.AutoSize = true;
            lblReturn.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dtpReturn = new DateTimePicker();
            dtpReturn.Size = new Size(350, 30);
            dtpReturn.Location = new Point(50, 245);
            dtpReturn.Format = DateTimePickerFormat.Custom;
            dtpReturn.CustomFormat = "dd/MM/yyyy hh:mm tt";

            // Button
            btnExit = new Button();
            btnExit.Text = "Mark Exit";
            btnExit.Size = new Size(350, 45);
            btnExit.Location = new Point(50, 300);
            btnExit.BackColor = Color.Crimson;
            btnExit.ForeColor = Color.White;
            btnExit.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnExit.Click += BtnExit_Click;

            this.Controls.Add(title);

            this.Controls.Add(lblReg);
            this.Controls.Add(txtRegNo);

            this.Controls.Add(lblReason);
            this.Controls.Add(txtReason);

            this.Controls.Add(lblReturn);
            this.Controls.Add(dtpReturn);

            this.Controls.Add(btnExit);
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            string reg = txtRegNo.Text.Trim();
            string reason = txtReason.Text.Trim();

            if (string.IsNullOrWhiteSpace(reg))
            {
                MessageBox.Show("Please enter Registration Number");
                return;
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("Please enter Exit Reason");
                return;
            }

            var student = db.Students
                            .FirstOrDefault(s => s.RegistrationNo == reg);

            if (student == null)
            {
                MessageBox.Show("Student not found!");
                return;
            }

            if (student.Status == "Outside")
            {
                MessageBox.Show("Student is already outside.");
                return;
            }

            // Update Status
            student.Status = "Outside";

            // Save Exit Record
            db.ExitRecords.Add(new ExitRecord
            {
                StudentId = student.StudentId,
                ExitDateTime = DateTime.Now,
                Reason = reason,
                ExpectedReturn = dtpReturn.Value
            });

            db.SaveChanges();

            MessageBox.Show("Exit Saved Successfully!");

            this.Close();
        }
    }
}