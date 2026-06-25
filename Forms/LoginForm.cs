using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp1HostelEntryExitSystem.Services;

namespace WindowsFormsApp1HostelEntryExitSystem.Forms
{
    public class LoginForm : Form
    {
        TextBox txtUsername;
        TextBox txtPassword;

        Button btnLogin;
        Button btnRegister;
        Button btnClear;

        public LoginForm()
        {
            // Form Settings
            this.Text = "Login";
            this.Size = new Size(550, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Main Panel
            Panel card = new Panel();
            card.Size = new Size(400, 300);
            card.Location = new Point(70, 50);
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "Hostel Entry Exit System";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(4, 107, 129);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(45, 20);

            // Username Label
            Label lblUser = new Label();
            lblUser.Text = "Username";
            lblUser.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblUser.Location = new Point(40, 80);
            lblUser.AutoSize = true;

            // Username TextBox
            txtUsername = new TextBox();
            txtUsername.Location = new Point(40, 105);
            txtUsername.Size = new Size(300, 30);
            txtUsername.Font = new Font("Segoe UI", 10);

            // Password Label
            Label lblPass = new Label();
            lblPass.Text = "Password";
            lblPass.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblPass.Location = new Point(40, 145);
            lblPass.AutoSize = true;

            // Password TextBox
            txtPassword = new TextBox();
            txtPassword.Location = new Point(40, 170);
            txtPassword.Size = new Size(300, 30);
            txtPassword.Font = new Font("Segoe UI", 10);
            txtPassword.PasswordChar = '*';

            // Login Button
            btnLogin = new Button();
            btnLogin.Text = "Login";
            btnLogin.Size = new Size(95, 40);
            btnLogin.Location = new Point(40, 230);
            btnLogin.BackColor = Color.FromArgb(4, 107, 129);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLogin.Click += BtnLogin_Click;

            // Register Button
            btnRegister = new Button();
            btnRegister.Text = "Register";
            btnRegister.Size = new Size(95, 40);
            btnRegister.Location = new Point(145, 230);
            btnRegister.BackColor = Color.FromArgb(177, 139, 255);
            btnRegister.ForeColor = Color.White;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnRegister.Click += BtnRegister_Click;

            // Clear Button
            btnClear = new Button();
            btnClear.Text = "Clear";
            btnClear.Size = new Size(95, 40);
            btnClear.Location = new Point(250, 230);
            btnClear.BackColor = Color.FromArgb(247, 201, 72);
            btnClear.ForeColor = Color.Black;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClear.Click += BtnClear_Click;

            // Add controls to panel
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblUser);
            card.Controls.Add(txtUsername);
            card.Controls.Add(lblPass);
            card.Controls.Add(txtPassword);
            card.Controls.Add(btnLogin);
            card.Controls.Add(btnRegister);
            card.Controls.Add(btnClear);

            // Add panel to form
            this.Controls.Add(card);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" ||
                txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            UserService userService = new UserService();

            bool result = userService.LoginUser(
                                txtUsername.Text.Trim(),
                                txtPassword.Text.Trim());

            if (result)
            {
                MessageBox.Show("Login Successful!");
                DashboardForm dashboard = new DashboardForm(txtUsername.Text.Trim());
                dashboard.Show();
;

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password.");
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm register = new RegisterForm();
            register.Show();
            this.Hide();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }
    }
}