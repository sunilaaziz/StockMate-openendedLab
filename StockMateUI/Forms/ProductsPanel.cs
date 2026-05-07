using StockMateUI.Helpers;
using StockMateUI.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace StockMateUI.Forms
{
    public class ProductsPanel : UserControl
    {
        private DataGridView grid = null!;
        private TextBox txtSearch = null!;
        private ComboBox cmbCategory = null!;
        private CheckBox chkLowStock = null!;
        private Button btnAdd = null!, btnEdit = null!, btnDelete = null!, btnRefresh = null!;
        private List<JObject> _products = new();

        public ProductsPanel() { InitializeComponent(); LoadProductsAsync(); }

        private void InitializeComponent()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 247, 250);

            var lblTitle = new Label
            {
                Text = "Products",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = true,
                Location = new Point(0, 0)
            };

            // ── Toolbar ────────────────────────────────────────────────────
            var toolbar = new Panel { Location = new Point(0, 40), Size = new Size(870, 45) };

            txtSearch = new TextBox
            {
                PlaceholderText = "🔍 Search products...",
                Size = new Size(200, 32),
                Location = new Point(0, 6),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += (s, e) => FilterGrid();

            cmbCategory = new ComboBox
            {
                Size = new Size(150, 32),
                Location = new Point(210, 6),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCategory.Items.Add("All Categories");
            cmbCategory.SelectedIndex = 0;
            cmbCategory.SelectedIndexChanged += (s, e) => FilterGrid();

            chkLowStock = new CheckBox
            {
                Text = "Low Stock Only",
                Location = new Point(370, 10),
                AutoSize = true,
                ForeColor = Color.FromArgb(245, 158, 11)
            };
            chkLowStock.CheckedChanged += (s, e) => FilterGrid();

            btnAdd = CreateBtn("+ Add Product", Color.FromArgb(37, 99, 235), 520);
            btnEdit = CreateBtn("✏ Edit", Color.FromArgb(16, 185, 129), 640);
            btnDelete = CreateBtn("🗑 Delete", Color.FromArgb(239, 68, 68), 720);
            btnRefresh = CreateBtn("↻ Refresh", Color.FromArgb(107, 114, 128), 800);

            btnAdd.Click += (s, e) => ShowProductDialog(null);
            btnEdit.Click += (s, e) => EditSelected();
            btnDelete.Click += (s, e) => DeleteSelectedAsync();
            btnRefresh.Click += (s, e) => LoadProductsAsync();

            if (!Session.IsAdmin) { btnAdd.Visible = false; btnEdit.Visible = false; btnDelete.Visible = false; }

            toolbar.Controls.AddRange(new Control[] { txtSearch, cmbCategory, chkLowStock, btnAdd, btnEdit, btnDelete, btnRefresh });

            // ── Grid ───────────────────────────────────────────────────────
            grid = new DataGridView
            {
                Location = new Point(0, 95),
                Size = new Size(870, 480),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9.5f),
                ColumnHeadersHeight = 38,
                RowTemplate = { Height = 34 }
            };

            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            this.Controls.AddRange(new Control[] { lblTitle, toolbar, grid });
        }

        private Button CreateBtn(string text, Color bg, int x) => new Button
        {
            Text = text, BackColor = bg, ForeColor = Color.White,
            Location = new Point(x, 4), Size = new Size(110, 34),
            FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };

        private async void LoadProductsAsync()
        {
            try
            {
                var result = await ApiClient.GetAsync<JArray>("products");
                _products = result?.Select(t => (JObject)t).ToList() ?? new();

                // Load categories into combo
                cmbCategory.Items.Clear();
                cmbCategory.Items.Add("All Categories");
                var cats = _products.Select(p => p["category"]?.ToString() ?? "").Distinct().OrderBy(c => c);
                foreach (var c in cats) cmbCategory.Items.Add(c);
                cmbCategory.SelectedIndex = 0;

                FilterGrid();
            }
            catch (Exception ex) { MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void FilterGrid()
        {
            var search = txtSearch.Text.ToLower();
            var cat = cmbCategory.SelectedItem?.ToString() ?? "All Categories";
            var lowOnly = chkLowStock.Checked;

            var filtered = _products.Where(p =>
            {
                var name = p["name"]?.ToString()?.ToLower() ?? "";
                var sku = p["sku"]?.ToString()?.ToLower() ?? "";
                var pCat = p["category"]?.ToString() ?? "";
                var isLow = p["isLowStock"]?.Value<bool>() ?? false;

                return (string.IsNullOrEmpty(search) || name.Contains(search) || sku.Contains(search))
                    && (cat == "All Categories" || pCat == cat)
                    && (!lowOnly || isLow);
            }).ToList();

            grid.Columns.Clear();
            grid.Rows.Clear();

            grid.Columns.Add("id", "ID"); grid.Columns["id"].Width = 50; grid.Columns["id"].Visible = false;
            grid.Columns.Add("name", "Product Name");
            grid.Columns.Add("sku", "SKU"); grid.Columns["sku"].Width = 100;
            grid.Columns.Add("category", "Category");
            grid.Columns.Add("price", "Price (PKR)"); grid.Columns["price"].Width = 110;
            grid.Columns.Add("stock", "Stock Qty"); grid.Columns["stock"].Width = 90;
            grid.Columns.Add("status", "Status"); grid.Columns["status"].Width = 100;
            grid.Columns.Add("supplier", "Supplier");
            grid.Columns.Add("value", "Total Value"); grid.Columns["value"].Width = 120;

            foreach (var p in filtered)
            {
                var qty = p["stockQuantity"]?.Value<int>() ?? 0;
                var isLow = p["isLowStock"]?.Value<bool>() ?? false;
                var isOut = p["isOutOfStock"]?.Value<bool>() ?? false;
                var status = isOut ? "Out of Stock" : isLow ? "Low Stock" : "In Stock";

                int rowIdx = grid.Rows.Add(
                    p["id"]?.ToString(),
                    p["name"]?.ToString(),
                    p["sku"]?.ToString(),
                    p["category"]?.ToString(),
                    $"{p["price"]?.Value<decimal>():N2}",
                    qty,
                    status,
                    p["supplierName"]?.ToString() ?? "—",
                    $"PKR {p["totalValue"]?.Value<decimal>():N0}"
                );

                // Color code status
                var row = grid.Rows[rowIdx];
                row.Cells["status"].Style.ForeColor = isOut ? Color.Red : isLow ? Color.DarkOrange : Color.Green;
                row.Cells["status"].Style.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            }
        }

        private void EditSelected()
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Select a product first."); return; }
            var id = int.Parse(grid.SelectedRows[0].Cells["id"].Value.ToString()!);
            var product = _products.FirstOrDefault(p => p["id"]?.Value<int>() == id);
            if (product != null) ShowProductDialog(product);
        }

        private async void DeleteSelectedAsync()
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Select a product first."); return; }
            var name = grid.SelectedRows[0].Cells["name"].Value.ToString();
            if (MessageBox.Show($"Delete '{name}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            var id = grid.SelectedRows[0].Cells["id"].Value.ToString();
            try
            {
                await ApiClient.DeleteAsync($"products/{id}");
                LoadProductsAsync();
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ShowProductDialog(JObject? product)
        {
            var dlg = new ProductDialog(product);
            if (dlg.ShowDialog() == DialogResult.OK) LoadProductsAsync();
        }
    }
}
