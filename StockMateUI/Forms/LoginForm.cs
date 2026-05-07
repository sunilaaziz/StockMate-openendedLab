using StockMateUI.Helpers;
using StockMateUI.Services;
using Newtonsoft.Json;

namespace StockMateUI.Forms
{
    public class LoginForm : Form
    {
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private Button btnLogin = null!;
        private Label lblError = null!;
        private PictureBox picLogo = null!;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "StockMate — Login";
            this.Size = new Size(420, 380);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10f);

            // Title label
            var lblTitle = new Label
            {
                Text = "📦 StockMate",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                AutoSize = true,
                Location = new Point(120, 30)
            };

            var lblSub = new Label
            {
                Text = "Inventory Management System",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(105, 72)
            };

            var lblUser = new Label { Text = "Username", Location = new Point(60, 120), AutoSize = true };
            txtUsername = new TextBox
            {
                Location = new Point(60, 142),
                Size = new Size(290, 30),
                PlaceholderText = "Enter username",
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblPass = new Label { Text = "Password", Location = new Point(60, 182), AutoSize = true };
            txtPassword = new TextBox
            {
                Location = new Point(60, 204),
                Size = new Size(290, 30),
                PasswordChar = '●',
                PlaceholderText = "Enter password",
                BorderStyle = BorderStyle.FixedSingle
            };
            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) LoginAsync(); };

            lblError = new Label
            {
                ForeColor = Color.Red,
                AutoSize = true,
                Location = new Point(60, 244),
                Text = ""
            };

            btnLogin = new Button
            {
                Text = "Login",
                Location = new Point(60, 265),
                Size = new Size(290, 40),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += (s, e) => LoginAsync();

            var lblHint = new Label
            {
                Text = "Default: admin / Admin@123",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8f),
                AutoSize = true,
                Location = new Point(130, 315)
            };

            this.Controls.AddRange(new Control[] {
                lblTitle, lblSub, lblUser, txtUsername,
                lblPass, txtPassword, lblError, btnLogin, lblHint
            });
        }

        private async void LoginAsync()
        {
            lblError.Text = "";
            btnLogin.Enabled = false;
            btnLogin.Text = "Logging in...";

            try
            {
                var result = await ApiClient.PostAsync<dynamic>("auth/login", new
                {
                    username = txtUsername.Text.Trim(),
                    password = txtPassword.Text
                });

                if (result == null) throw new Exception("No response from server");

                string token = result.token.ToString();
                string username = result.username.ToString();
                string role = result.role.ToString();
                string name = result.name.ToString();

                ApiClient.SetToken(token);
                Session.Set(username, role, name);

                var dashboard = new MainForm();
                dashboard.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Login";
            }
        }
    }
}
