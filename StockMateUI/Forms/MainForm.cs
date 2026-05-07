using StockMateUI.Helpers;
using StockMateUI.Services;
using Newtonsoft.Json;

namespace StockMateUI.Forms
{
    public class MainForm : Form
    {
        private Panel pnlSidebar = null!;
        private Panel pnlContent = null!;
        private Label lblWelcome = null!;
        private Button btnDashboard = null!, btnProducts = null!, btnStock = null!, btnSuppliers = null!, btnLogout = null!;

        public MainForm()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void InitializeComponent()
        {
            this.Text = "StockMate — Inventory Management";
            this.Size = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10f);
            this.FormClosing += (s, e) => Application.Exit();

            // ── Sidebar ────────────────────────────────────────────────────
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            var lblBrand = new Label
            {
                Text = "📦 StockMate",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                Location = new Point(20, 20),
                AutoSize = true
            };

            lblWelcome = new Label
            {
                Text = $"👤 {Session.Name}\n{Session.Role}",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 9f),
                Location = new Point(20, 60),
                AutoSize = true
            };

            btnDashboard = CreateSidebarBtn("🏠  Dashboard", 110);
            btnProducts  = CreateSidebarBtn("📦  Products",  160);
            btnStock     = CreateSidebarBtn("🔄  Stock Transactions", 210);
            btnSuppliers = CreateSidebarBtn("🏭  Suppliers", 260);
            btnLogout    = CreateSidebarBtn("🚪  Logout",    580);

            btnDashboard.Click += (s, e) => LoadDashboard();
            btnProducts.Click  += (s, e) => LoadPanel(new ProductsPanel());
            btnStock.Click     += (s, e) => LoadPanel(new StockPanel());
            btnSuppliers.Click += (s, e) => LoadPanel(new SuppliersPanel());
            btnLogout.Click    += (s, e) => Logout();

            pnlSidebar.Controls.AddRange(new Control[] {
                lblBrand, lblWelcome, btnDashboard, btnProducts, btnStock, btnSuppliers, btnLogout
            });

            // ── Content Area ───────────────────────────────────────────────
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(20)
            };

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlSidebar);
        }

        private Button CreateSidebarBtn(string text, int y)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(0, y),
                Size = new Size(220, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 10f),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(30, 41, 59);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.Transparent;
            return btn;
        }

        private void LoadPanel(Control panel)
        {
            pnlContent.Controls.Clear();
            panel.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(panel);
        }

        private async void LoadDashboard()
        {
            pnlContent.Controls.Clear();

            var lblTitle = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = true,
                Location = new Point(10, 10)
            };
            pnlContent.Controls.Add(lblTitle);

            try
            {
                var stats = await ApiClient.GetAsync<dynamic>("stock/dashboard");
                if (stats == null) return;

                int totalProducts    = (int)stats.totalProducts;
                int lowStock         = (int)stats.lowStockCount;
                int outOfStock       = (int)stats.outOfStockCount;
                int suppliers        = (int)stats.totalSuppliers;
                decimal totalValue   = (decimal)stats.totalInventoryValue;
                int todayTx          = (int)stats.todayTransactions;

                var cards = new[]
                {
                    ("Total Products",    totalProducts.ToString(),          Color.FromArgb(37, 99, 235),  "📦"),
                    ("Low Stock Items",   lowStock.ToString(),               Color.FromArgb(245, 158, 11), "⚠️"),
                    ("Out of Stock",      outOfStock.ToString(),             Color.FromArgb(239, 68, 68),  "❌"),
                    ("Total Suppliers",   suppliers.ToString(),              Color.FromArgb(16, 185, 129), "🏭"),
                    ("Inventory Value",   $"PKR {totalValue:N0}",            Color.FromArgb(139, 92, 246), "💰"),
                    ("Today's Transactions", todayTx.ToString(),            Color.FromArgb(6, 182, 212),  "🔄"),
                };

                int x = 10, y = 60, col = 0;
                foreach (var (label, value, color, icon) in cards)
                {
                    var card = CreateStatCard(label, value, color, icon);
                    card.Location = new Point(x, y);
                    pnlContent.Controls.Add(card);
                    col++;
                    x += 270;
                    if (col == 3) { x = 10; y += 160; col = 0; }
                }

                // Low stock alert panel
                if (lowStock > 0 || outOfStock > 0)
                {
                    var alert = new Panel
                    {
                        Location = new Point(10, y + 20),
                        Size = new Size(800, 50),
                        BackColor = Color.FromArgb(254, 243, 199),
                        BorderStyle = BorderStyle.FixedSingle
                    };
                    alert.Controls.Add(new Label
                    {
                        Text = $"⚠️  Warning: {lowStock} items are low on stock and {outOfStock} items are out of stock. Please restock soon.",
                        ForeColor = Color.FromArgb(146, 64, 14),
                        Font = new Font("Segoe UI", 10f),
                        AutoSize = true,
                        Location = new Point(10, 14)
                    });
                    pnlContent.Controls.Add(alert);
                }
            }
            catch (Exception ex)
            {
                pnlContent.Controls.Add(new Label
                {
                    Text = $"Could not load dashboard: {ex.Message}",
                    ForeColor = Color.Red,
                    AutoSize = true,
                    Location = new Point(10, 60)
                });
            }
        }

        private Panel CreateStatCard(string label, string value, Color color, string icon)
        {
            var card = new Panel
            {
                Size = new Size(255, 130),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            // Colored left border strip
            var strip = new Panel { Size = new Size(6, 130), BackColor = color, Location = new Point(0, 0) };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI", 22f),
                AutoSize = true,
                Location = new Point(20, 20)
            };
            var lblVal = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = color,
                AutoSize = true,
                Location = new Point(65, 20)
            };
            var lblLbl = new Label
            {
                Text = label,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(20, 90)
            };

            card.Controls.AddRange(new Control[] { strip, lblIcon, lblVal, lblLbl });
            return card;
        }

        private void Logout()
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ApiClient.ClearToken();
                Session.Clear();
                var login = new LoginForm();
                login.Show();
                this.Close();
            }
        }
    }
}
