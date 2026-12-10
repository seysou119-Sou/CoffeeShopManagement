using CoffeeShopManagement.Data;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CoffeeShopManagement.Forms
{
    public class LoginForm : Form
    {
        private readonly TextBox txtUsername = new() { Width = 300, Height = 34, PlaceholderText = "Your username" };
        private readonly TextBox txtPassword = new() { Width = 300, Height = 34, UseSystemPasswordChar = true, PlaceholderText = "Your password" };
        private readonly Button btnLogin = UiTheme.Button("Sign in", true);

        public AuthenticatedUser? CurrentUser { get; private set; }

        public LoginForm()
        {
            Text = "Coffee House | Sign in";
            BackColor = UiTheme.Cream;
            ForeColor = UiTheme.Ink;
            Font = UiTheme.BodyFont;
            Width = 850;
            Height = 540;
            MinimumSize = new Size(850, 540);
            MaximumSize = new Size(850, 540);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var brand = new Panel { Dock = DockStyle.Left, Width = 330, BackColor = UiTheme.Coffee };
            brand.Controls.Add(new Label { Text = "☕", AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI Emoji", 46F), Location = new Point(42, 105) });
            brand.Controls.Add(new Label { Text = "COFFEE HOUSE", AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 16F), Location = new Point(42, 190) });
            brand.Controls.Add(new Label { Text = "A better day starts here.", AutoSize = true, ForeColor = Color.FromArgb(224, 206, 190), Font = new Font("Segoe UI", 10F), Location = new Point(44, 226) });
            Controls.Add(brand);

            var formPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(55, 74, 45, 40), BackColor = UiTheme.Cream };
            formPanel.Controls.Add(new Label { Text = "Welcome back", AutoSize = true, Font = new Font("Segoe UI Semibold", 22F), ForeColor = UiTheme.Coffee, Location = new Point(0, 0) });
            formPanel.Controls.Add(new Label { Text = "Sign in to manage your coffee shop.", AutoSize = true, ForeColor = UiTheme.Muted, Location = new Point(2, 42) });
            formPanel.Controls.Add(new Label { Text = "USERNAME", AutoSize = true, ForeColor = UiTheme.Muted, Font = new Font("Segoe UI Semibold", 8F), Location = new Point(2, 105) });
            txtUsername.Location = new Point(0, 128);
            UiTheme.StyleInput(txtUsername);
            formPanel.Controls.Add(txtUsername);
            formPanel.Controls.Add(new Label { Text = "PASSWORD", AutoSize = true, ForeColor = UiTheme.Muted, Font = new Font("Segoe UI Semibold", 8F), Location = new Point(2, 180) });
            txtPassword.Location = new Point(0, 203);
            UiTheme.StyleInput(txtPassword);
            formPanel.Controls.Add(txtPassword);
            btnLogin.Location = new Point(0, 268);
            btnLogin.Width = 300;
            btnLogin.Height = 44;
            formPanel.Controls.Add(btnLogin);
            formPanel.Controls.Add(new Label { Text = "Authorized staff only", AutoSize = true, ForeColor = UiTheme.Muted, Location = new Point(2, 333) });
            Controls.Add(formPanel);

            btnLogin.Click += BtnLogin_Click;
            AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                var user = AuthService.Login(txtUsername.Text.Trim(), txtPassword.Text);
                if (user == null)
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                CurrentUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
