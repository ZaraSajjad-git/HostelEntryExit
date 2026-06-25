using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1HostelEntryExitSystem.Services;

namespace WindowsFormsApp1HostelEntryExitSystem.Forms
{
    public class RegisterForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;

        private Button btnRegister;
        private Button btnClear;
        private Button btnBack;

        public RegisterForm()
        {
            // Form Settings
            this.Text = "Register";
            this.Size = new Size(550, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Main Card Panel
            Panel card = new Panel();
            card.Size = new Size(420, 360);
            card.Location = new Point(55, 50);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "Create New Account";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(4, 107, 129);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(85, 25);

            // Username Label
            Label lblUsername = new Label();
            lblUsername.Text = "Username";
            lblUsername.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(50, 90);

            // Username TextBox
            txtUsername = new TextBox();
            txtUsername.Location = new Point(50, 115);
            txtUsername.Size = new Size(320, 30);
            txtUsername.Font = new Font("Segoe UI", 10);

            // Password Label
            Label lblPassword = new Label();
            lblPassword.Text = "Password";
            lblPassword.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(50, 155);

            // Password TextBox
            txtPassword = new TextBox();
            txtPassword.Location = new Point(50, 180);
            txtPassword.Size = new Size(320, 30);
            txtPassword.Font = new Font("Segoe UI", 10);
            txtPassword.PasswordChar = '*';

            // Confirm Password Label
            Label lblConfirm = new Label();
            lblConfirm.Text = "Confirm Password";
            lblConfirm.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblConfirm.AutoSize = true;
            lblConfirm.Location = new Point(50, 220);

            // Confirm Password TextBox
            txtConfirmPassword = new TextBox();
            txtConfirmPassword.Location = new Point(50, 245);
            txtConfirmPassword.Size = new Size(320, 30);
            txtConfirmPassword.Font = new Font("Segoe UI", 10);
            txtConfirmPassword.PasswordChar = '*';

            // Register Button
            btnRegister = new Button();
            btnRegister.Text = "Register";
            btnRegister.Size = new Size(100, 40);
            btnRegister.Location = new Point(40, 300);
            btnRegister.BackColor = Color.FromArgb(4, 107, 129);
            btnRegister.ForeColor = Color.White;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRegister.Click += BtnRegister_Click;

            // Clear Button
            btnClear = new Button();
            btnClear.Text = "Clear";
            btnClear.Size = new Size(100, 40);
            btnClear.Location = new Point(160, 300);
            btnClear.BackColor = Color.FromArgb(247, 201, 72);
            btnClear.ForeColor = Color.Black;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClear.Click += BtnClear_Click;

            // Back Button
            btnBack = new Button();
            btnBack.Text = "Back";
            btnBack.Size = new Size(100, 40);
            btnBack.Location = new Point(280, 300);
            btnBack.BackColor = Color.FromArgb(177, 139, 255);
            btnBack.ForeColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnBack.Click += BtnBack_Click;

            // Add Controls to Card
            card.Controls.Add(lblTitle);

            card.Controls.Add(lblUsername);
            card.Controls.Add(txtUsername);

            card.Controls.Add(lblPassword);
            card.Controls.Add(txtPassword);

            card.Controls.Add(lblConfirm);
            card.Controls.Add(txtConfirmPassword);

            card.Controls.Add(btnRegister);
            card.Controls.Add(btnClear);
            card.Controls.Add(btnBack);

            // Add Card to Form
            this.Controls.Add(card);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" ||
                txtPassword.Text.Trim() == "" ||
                txtConfirmPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            UserService userService = new UserService();

            bool result = userService.RegisterUser(
                                txtUsername.Text.Trim(),
                                txtPassword.Text.Trim());

            if (result)
            {
                MessageBox.Show("User Registered Successfully!");

                LoginForm login = new LoginForm();
                login.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Username already exists.");
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();

            txtUsername.Focus();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();

            this.Hide();
        }
    }
}