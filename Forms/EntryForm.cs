using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp1HostelEntryExitSystem.Models;
using WindowsFormsApp1HostelEntryExitSystem.Data;

namespace WindowsFormsApp1HostelEntryExitSystem.Forms
{
    public class EntryForm : Form
    {
        private HostelDbContext db = new HostelDbContext();

        private TextBox txtRegNo;
        private Button btnEntry;

        public EntryForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Entry Form";
            this.Size = new Size(400, 250);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Label title = new Label();
            title.Text = "Student Entry";
            title.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            title.Location = new Point(120, 20);
            title.AutoSize = true;

            txtRegNo = new TextBox();
            txtRegNo.Size = new Size(250, 30);
            txtRegNo.Location = new Point(70, 70);

            btnEntry = new Button();
            btnEntry.Text = "Mark Entry";
            btnEntry.Size = new Size(250, 40);
            btnEntry.Location = new Point(70, 120);
            btnEntry.BackColor = Color.SeaGreen;
            btnEntry.ForeColor = Color.White;
            btnEntry.Click += BtnEntry_Click;

            this.Controls.Add(title);
            this.Controls.Add(txtRegNo);
            this.Controls.Add(btnEntry);
        }

        private void BtnEntry_Click(object sender, EventArgs e)
        {
            string reg = txtRegNo.Text.Trim();

            if (string.IsNullOrWhiteSpace(reg))
            {
                MessageBox.Show("Enter Registration Number");
                return;
            }

            var student = db.Students
                            .FirstOrDefault(s => s.RegistrationNo == reg);

            if (student == null)
            {
                MessageBox.Show("Student not found!");
                return;
            }

            // Update student status
            student.Status = "Inside";

            // Save entry record
            db.EntryRecords.Add(new EntryRecord
            {
                StudentId = student.StudentId,
                EntryDateTime = DateTime.Now
            });

            // Save changes in database
            db.SaveChanges();

            MessageBox.Show("Entry Saved Successfully!");
            this.Close();
        }
    }
}