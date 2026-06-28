using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using WindowsFormsApp1HostelEntryExitSystem.Services;
using WindowsFormsApp1HostelEntryExitSystem.Controls;

namespace WindowsFormsApp1HostelEntryExitSystem.Forms
{
    public class RegisterForm : Form
    {
        // ── Fields ────────────────────────────────────────────────────────────
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private Button btnRegister;
        private Button btnClear;
        private Button btnBack;

        // ── Design Tokens (Premium Teal Blue Fluent UI Palette) ───────────────
        private static readonly Color ColPrimary = Color.FromArgb(0, 141, 142);       // Deep Teal Blue
        private static readonly Color ColPrimaryDark = Color.FromArgb(0, 107, 108);

        private static readonly Color ColSecondary = Color.FromArgb(74, 105, 134);     // Muted Slate Blue
        private static readonly Color ColSecondaryDark = Color.FromArgb(53, 76, 98);

        private static readonly Color ColMutedAction = Color.FromArgb(220, 85, 85);       // Muted Rose
        private static readonly Color ColMutedActionDark = Color.FromArgb(185, 65, 65);

        private static readonly Color ColSurface = Color.FromArgb(255, 255, 255);
        private static readonly Color ColBackground = Color.FromArgb(243, 246, 249);
        private static readonly Color ColBorder = Color.FromArgb(218, 226, 233);
        private static readonly Color ColText = Color.FromArgb(28, 37, 48);
        private static readonly Color ColTextMuted = Color.FromArgb(115, 128, 142);

        private static readonly Font FontTitle = new Font("Segoe UI Semibold", 20, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font FontSub = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontLabel = new Font("Segoe UI Semibold", 9, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font FontInput = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
        private static readonly Font FontButton = new Font("Segoe UI Semibold", 10, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Font FontHint = new Font("Segoe UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);

        public RegisterForm()
        {
            BuildForm();
        }

        private void BuildForm()
        {
            this.Text = "Hostel Entry & Exit System – Register";
            this.Size = new Size(520, 660);
            this.MinimumSize = new Size(520, 660);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = ColBackground;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = FontInput;

            Panel stripe = new Panel
            {
                Dock = DockStyle.Top,
                Height = 6,
                BackColor = ColPrimary
            };
            this.Controls.Add(stripe);

            Panel outer = new Panel
            {
                Size = new Size(420, 570),
                BackColor = Color.Transparent
            };
            outer.Location = new Point(
                (this.ClientSize.Width - outer.Width) / 2,
                (this.ClientSize.Height - outer.Height) / 2 + 10);
            this.Controls.Add(outer);
            this.Controls.SetChildIndex(outer, 0);

            // True Circle Head Accent
            PictureBox icon = new PictureBox
            {
                Size = new Size(76, 76),
                Location = new Point((outer.Width - 76) / 2, 0),
                BackColor = Color.Transparent
            };
            icon.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = RoundedRect(new Rectangle(0, 0, 75, 75), 37))
                using (var br = new SolidBrush(ColPrimary))
                {
                    e.Graphics.FillPath(br, path);
                }
                using (var f = new Font("Segoe UI", 24, FontStyle.Bold, GraphicsUnit.Point))
                using (var br = new SolidBrush(Color.White))
                {
                    var sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    e.Graphics.DrawString("✎", f, br, new RectangleF(0, -2, 76, 76), sf);
                }
            };
            outer.Controls.Add(icon);

            Label lblTitle = new Label
            {
                Text = "Create New Account",
                Font = FontTitle,
                ForeColor = ColText,
                AutoSize = false,
                Size = new Size(420, 38),
                Location = new Point(0, 86),
                TextAlign = ContentAlignment.MiddleCenter
            };
            outer.Controls.Add(lblTitle);

            Label lblSub = new Label
            {
                Text = "Fill in the details below to register",
                Font = FontSub,
                ForeColor = ColTextMuted,
                AutoSize = false,
                Size = new Size(420, 22),
                Location = new Point(0, 126),
                TextAlign = ContentAlignment.MiddleCenter
            };
            outer.Controls.Add(lblSub);

            RoundedPanel card = new RoundedPanel(16)
            {
                Size = new Size(420, 370),
                Location = new Point(0, 165),
                BackColor = ColSurface,
                Padding = new Padding(32, 28, 32, 28)
            };
            outer.Controls.Add(card);

            int cy = card.Padding.Top;
            int innerWidth = card.Width - card.Padding.Horizontal;

            card.Controls.Add(MakeLabel("Username", new Point(card.Padding.Left, cy)));
            cy += 22;

            Panel txtUsernameWrapper = MakeTextBox(new Point(card.Padding.Left, cy), innerWidth, out txtUsername);
            card.Controls.Add(txtUsernameWrapper);
            cy += 55;

            card.Controls.Add(MakeLabel("Password", new Point(card.Padding.Left, cy)));
            cy += 22;

            Panel txtPasswordWrapper = MakeTextBox(new Point(card.Padding.Left, cy), innerWidth, out txtPassword);
            txtPassword.PasswordChar = '●';
            card.Controls.Add(txtPasswordWrapper);
            cy += 40;

            Label hint = new Label
            {
                Text = "Use at least 6 characters",
                Font = FontHint,
                ForeColor = ColTextMuted,
                AutoSize = true,
                Location = new Point(card.Padding.Left, cy)
            };
            card.Controls.Add(hint);
            cy += 22;

            card.Controls.Add(MakeLabel("Confirm Password", new Point(card.Padding.Left, cy)));
            cy += 22;

            Panel txtConfirmPasswordWrapper = MakeTextBox(new Point(card.Padding.Left, cy), innerWidth, out txtConfirmPassword);
            txtConfirmPassword.PasswordChar = '●';
            txtConfirmPassword.TextChanged += ConfirmPassword_TextChanged;
            card.Controls.Add(txtConfirmPasswordWrapper);
            cy += 55;

            Panel div = new Panel
            {
                Size = new Size(innerWidth, 1),
                Location = new Point(card.Padding.Left, cy),
                BackColor = ColBorder
            };
            card.Controls.Add(div);
            cy += 18;

            int btnW = (innerWidth - 16) / 3;

            btnRegister = MakeButton("Register", ColPrimary, ColPrimaryDark, Color.White, new Point(card.Padding.Left, cy), new Size(btnW, 44));
            btnClear = MakeButton("Clear", ColMutedAction, ColMutedActionDark, Color.White, new Point(card.Padding.Left + btnW + 8, cy), new Size(btnW, 44));
            btnBack = MakeButton("Back", ColSecondary, ColSecondaryDark, Color.White, new Point(card.Padding.Left + (btnW * 2) + 16, cy), new Size(btnW, 44));

            btnRegister.Click += BtnRegister_Click;
            btnClear.Click += BtnClear_Click;
            btnBack.Click += BtnBack_Click;

            card.Controls.Add(btnRegister);
            card.Controls.Add(btnClear);
            card.Controls.Add(btnBack);

            Label lblFooter = new Label
            {
                Text = "© 2026 Hostel Management System",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = ColTextMuted,
                AutoSize = false,
                Size = new Size(420, 20),
                Location = new Point(0, 542),
                TextAlign = ContentAlignment.MiddleCenter
            };
            outer.Controls.Add(lblFooter);

            txtConfirmPassword.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; BtnRegister_Click(s, e); }
            };
        }

        private void ConfirmPassword_TextChanged(object sender, EventArgs e)
        {
            Control wrapper = txtConfirmPassword.Parent;
            if (txtConfirmPassword.Text.Length == 0)
            {
                wrapper.BackColor = Color.FromArgb(245, 247, 250);
                txtConfirmPassword.BackColor = Color.FromArgb(245, 247, 250);
                return;
            }

            bool match = txtConfirmPassword.Text == txtPassword.Text;
            Color matchColor = match ? Color.FromArgb(235, 255, 245) : Color.FromArgb(255, 238, 238);

            wrapper.BackColor = matchColor;
            txtConfirmPassword.BackColor = matchColor;
        }

        private static Label MakeLabel(string text, Point loc) =>
            new Label
            {
                Text = text.ToUpper(),
                Font = FontLabel,
                ForeColor = ColPrimaryDark,
                AutoSize = true,
                Location = loc
            };

        private static Panel MakeTextBox(Point loc, int width, out TextBox internalTextBox)
        {
            Panel wrapperPanel = new Panel
            {
                Location = loc,
                Size = new Size(width, 34),
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(8, 7, 8, 5)
            };

            var tb = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = FontInput,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(245, 247, 250),
                ForeColor = ColText
            };

            wrapperPanel.Paint += (s, e) =>
            {
                Color underlineColor = tb.Focused ? ColPrimary : ColBorder;
                int thickness = tb.Focused ? 2 : 1;
                using (var pen = new Pen(underlineColor, thickness))
                {
                    e.Graphics.DrawLine(pen, 0, wrapperPanel.Height - thickness, wrapperPanel.Width, wrapperPanel.Height - thickness);
                }
            };

            tb.GotFocus += (s, e) => {
                if (tb.BackColor != Color.FromArgb(235, 255, 245) && tb.BackColor != Color.FromArgb(255, 238, 238))
                {
                    wrapperPanel.BackColor = Color.White; tb.BackColor = Color.White;
                }
                wrapperPanel.Invalidate();
            };

            tb.LostFocus += (s, e) => {
                if (tb.BackColor == Color.White)
                {
                    wrapperPanel.BackColor = Color.FromArgb(245, 247, 250); tb.BackColor = Color.FromArgb(245, 247, 250);
                }
                wrapperPanel.Invalidate();
            };

            wrapperPanel.Controls.Add(tb);
            internalTextBox = tb;
            return wrapperPanel;
        }

        private static Button MakeButton(string text, Color bg, Color hover, Color fg, Point loc, Size size)
        {
            var btn = new Button
            {
                Text = text,
                Location = loc,
                Size = size,
                Font = FontButton,
                ForeColor = fg,
                BackColor = bg,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = hover;
            btn.MouseLeave += (s, e) => btn.BackColor = bg;
            return btn;
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (e.Control is RoundedPanel rp)
            {
                rp.Parent.Paint += (s, pe) =>
                {
                    pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    for (int i = 1; i <= 6; i++)
                    {
                        using (var path = RoundedRect(new Rectangle(rp.Location.X - i, rp.Location.Y - i + 1, rp.Width + (i * 2), rp.Height + (i * 2)), 16 + i))
                        using (var pen = new Pen(Color.FromArgb(12 / i, 20, 30, 40), 1))
                        {
                            pe.Graphics.DrawPath(pen, path);
                        }
                    }
                };
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Please fill all fields.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UserService userService = new UserService();
            bool result = userService.RegisterUser(txtUsername.Text.Trim(), txtPassword.Text.Trim());

            if (result)
            {
                MessageBox.Show("User Registered Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoginForm login = new LoginForm();
                login.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Username already exists.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();

            Control wrapper = txtConfirmPassword.Parent;
            wrapper.BackColor = Color.FromArgb(245, 247, 250);
            txtConfirmPassword.BackColor = Color.FromArgb(245, 247, 250);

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