using StockMateUI.Services;
using Newtonsoft.Json.Linq;

namespace StockMateUI.Forms
{
    public class StockPanel : UserControl
    {
        private DataGridView grid = null!;
        private ComboBox cmbProduct = null!, cmbType = null!;
        private TextBox txtQty = null!, txtNote = null!;
        private Button btnProcess = null!, btnRefresh = null!;
        private Label lblStock = null!;
        private List<JObject> _products = new();

        public StockPanel() { InitializeComponent(); LoadDataAsync(); }

        private void InitializeComponent()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 247, 250);

            var lblTitle = new Label
            {
                Text = "Stock Transactions",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = true,
                Location = new Point(0, 0)
            };

            // ── Transaction Form ───────────────────────────────────────────
            var pnlForm = new Panel
            {
                Location = new Point(0, 40),
                Size = new Size(870, 130),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblFormTitle = new Label
            {
                Text = "Process New Transaction",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235),
                AutoSize = true,
                Location = new Point(12, 10)
            };

            var lblP = new Label { Text = "Product", AutoSize = true, Location = new Point(12, 42), ForeColor = Color.Gray };
            cmbProduct = new ComboBox { Location = new Point(12, 60), Size = new Size(240, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbProduct.SelectedIndexChanged += (s, e) => UpdateStockLabel();

            lblStock = new Label { Text = "Current Stock: —", AutoSize = true, Location = new Point(12, 92), ForeColor = Color.FromArgb(107, 114, 128) };

            var lblT = new Label { Text = "Type", AutoSize = true, Location = new Point(265, 42), ForeColor = Color.Gray };
            cmbType = new ComboBox { Location = new Point(265, 60), Size = new Size(140, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new[] { "StockIn", "StockOut", "Adjustment" });
            cmbType.SelectedIndex = 0;

            var lblQ = new Label { Text = "Quantity", AutoSize = true, Location = new Point(418, 42), ForeColor = Color.Gray };
            txtQty = new TextBox { Location = new Point(418, 60), Size = new Size(100, 28), BorderStyle = BorderStyle.FixedSingle, Text = "1" };

            var lblN = new Label { Text = "Note", AutoSize = true, Location = new Point(530, 42), ForeColor = Color.Gray };
            txtNote = new TextBox { Location = new Point(530, 60), Size = new Size(220, 28), BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "Optional note..." };

            btnProcess = new Button
            {
                Text = "✓ Process",
                Location = new Point(764, 55),
                Size = new Size(90, 36),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnProcess.FlatAppearance.BorderSize = 0;
            btnProcess.Click += (s, e) => ProcessTransactionAsync();

            pnlForm.Controls.AddRange(new Control[] { lblFormTitle, lblP, cmbProduct, lblStock, lblT, cmbType, lblQ, txtQty, lblN, txtNote, btnProcess });

            // ── Grid ───────────────────────────────────────────────────────
            var lblHistory = new Label
            {
                Text = "Recent Transactions",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85),
                AutoSize = true,
                Location = new Point(0, 185)
            };

            btnRefresh = new Button
            {
                Text = "↻ Refresh",
                Location = new Point(790, 182),
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(107, 114, 128),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadTransactionsAsync();

            grid = new DataGridView
            {
                Location = new Point(0, 220),
                Size = new Size(870, 360),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9.5f),
                ColumnHeadersHeight = 36,
                RowTemplate = { Height = 32 }
            };
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            grid.EnableHeadersVisualStyles = false;

            this.Controls.AddRange(new Control[] { lblTitle, pnlForm, lblHistory, btnRefresh, grid });
        }

        private async void LoadDataAsync()
        {
            await LoadProductsAsync();
            await LoadTransactionsAsync();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var result = await ApiClient.GetAsync<JArray>("products");
                _products = result?.Select(t => (JObject)t).ToList() ?? new();
                cmbProduct.Items.Clear();
                cmbProduct.Items.Add("— Select Product —");
                foreach (var p in _products)
                    cmbProduct.Items.Add($"{p["name"]} [SKU:{p["sku"]}] [ID:{p["id"]}]");
                cmbProduct.SelectedIndex = 0;
            }
            catch { }
        }

        private void UpdateStockLabel()
        {
            var sel = cmbProduct.SelectedItem?.ToString() ?? "";
            var match = System.Text.RegularExpressions.Regex.Match(sel, @"\[ID:(\d+)\]");
            if (!match.Success) { lblStock.Text = "Current Stock: —"; return; }
            int id = int.Parse(match.Groups[1].Value);
            var product = _products.FirstOrDefault(p => p["id"]?.Value<int>() == id);
            var qty = product?["stockQuantity"]?.Value<int>() ?? 0;
            var isLow = product?["isLowStock"]?.Value<bool>() ?? false;
            lblStock.Text = $"Current Stock: {qty}";
            lblStock.ForeColor = isLow ? Color.DarkOrange : Color.FromArgb(16, 185, 129);
        }

        private async Task LoadTransactionsAsync()
        {
            try
            {
                var result = await ApiClient.GetAsync<JArray>("stock?days=30");
                var txList = result?.Select(t => (JObject)t).ToList() ?? new();

                grid.Columns.Clear();
                grid.Rows.Clear();
                grid.Columns.Add("date", "Date/Time");
                grid.Columns.Add("product", "Product");
                grid.Columns.Add("type", "Type");
                grid.Columns.Add("qty", "Quantity"); grid.Columns["qty"].Width = 80;
                grid.Columns.Add("by", "Performed By");
                grid.Columns.Add("note", "Note");

                foreach (var t in txList)
                {
                    var type = t["type"]?.ToString() ?? "";
                    var date = DateTime.TryParse(t["transactionDate"]?.ToString(), out var dt) ? dt.ToString("dd MMM yyyy HH:mm") : "";
                    int rowIdx = grid.Rows.Add(date, t["productName"], type, t["quantity"], t["performedBy"], t["note"]);

                    var row = grid.Rows[rowIdx];
                    row.Cells["type"].Style.ForeColor = type == "Stock In" ? Color.Green : type == "Stock Out" ? Color.Red : Color.DarkOrange;
                    row.Cells["type"].Style.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                }
            }
            catch (Exception ex) { MessageBox.Show($"Error loading transactions: {ex.Message}"); }
        }

        private async void ProcessTransactionAsync()
        {
            var sel = cmbProduct.SelectedItem?.ToString() ?? "";
            var match = System.Text.RegularExpressions.Regex.Match(sel, @"\[ID:(\d+)\]");
            if (!match.Success) { MessageBox.Show("Please select a product."); return; }
            if (!int.TryParse(txtQty.Text, out int qty) || qty <= 0) { MessageBox.Show("Enter a valid quantity."); return; }

            btnProcess.Enabled = false;
            try
            {
                await ApiClient.PostAsync<JObject>("stock/transaction", new
                {
                    productId = int.Parse(match.Groups[1].Value),
                    type = cmbType.SelectedItem?.ToString() ?? "StockIn",
                    quantity = qty,
                    note = txtNote.Text.Trim()
                });

                MessageBox.Show("Transaction processed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtQty.Text = "1";
                txtNote.Text = "";
                await LoadProductsAsync();
                await LoadTransactionsAsync();
                UpdateStockLabel();
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { btnProcess.Enabled = true; }
        }
    }
}
