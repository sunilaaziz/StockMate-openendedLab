using StockMateUI.Helpers;
using StockMateUI.Services;
using Newtonsoft.Json.Linq;

namespace StockMateUI.Forms
{
    public class SuppliersPanel : UserControl
    {
        private DataGridView grid = null!;
        private Button btnAdd = null!, btnEdit = null!, btnDelete = null!;
        private List<JObject> _suppliers = new();

        public SuppliersPanel() { InitializeComponent(); LoadSuppliersAsync(); }

        private void InitializeComponent()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(245, 247, 250);

            var lblTitle = new Label
            {
                Text = "Suppliers",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                AutoSize = true,
                Location = new Point(0, 0)
            };

            var toolbar = new Panel { Location = new Point(0, 40), Size = new Size(870, 45) };

            btnAdd = MakeBtn("+ Add Supplier", Color.FromArgb(37, 99, 235), 0);
            btnEdit = MakeBtn("✏ Edit", Color.FromArgb(16, 185, 129), 150);
            btnDelete = MakeBtn("🗑 Delete", Color.FromArgb(239, 68, 68), 250);

            btnAdd.Click += (s, e) => ShowDialog(null);
            btnEdit.Click += (s, e) => EditSelected();
            btnDelete.Click += (s, e) => DeleteSelectedAsync();

            if (!Session.IsAdmin) { btnAdd.Visible = false; btnEdit.Visible = false; btnDelete.Visible = false; }
            toolbar.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });

            grid = new DataGridView
            {
                Location = new Point(0, 95),
                Size = new Size(870, 480),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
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
            grid.EnableHeadersVisualStyles = false;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            this.Controls.AddRange(new Control[] { lblTitle, toolbar, grid });
        }

        private Button MakeBtn(string text, Color bg, int x) => new Button
        {
            Text = text, BackColor = bg, ForeColor = Color.White,
            Location = new Point(x, 4), Size = new Size(130, 34),
            FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };

        private async void LoadSuppliersAsync()
        {
            try
            {
                var result = await ApiClient.GetAsync<JArray>("suppliers");
                _suppliers = result?.Select(t => (JObject)t).ToList() ?? new();

                grid.Columns.Clear();
                grid.Rows.Clear();
                grid.Columns.Add("id", "ID"); grid.Columns["id"].Visible = false;
                grid.Columns.Add("name", "Contact Name");
                grid.Columns.Add("company", "Company");
                grid.Columns.Add("email", "Email");
                grid.Columns.Add("phone", "Phone");
                grid.Columns.Add("address", "Address");
                grid.Columns.Add("products", "Products"); grid.Columns["products"].Width = 80;

                foreach (var s in _suppliers)
                    grid.Rows.Add(s["id"], s["name"], s["companyName"], s["email"], s["phone"], s["address"], s["productCount"]);
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }

        private void EditSelected()
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Select a supplier first."); return; }
            var id = int.Parse(grid.SelectedRows[0].Cells["id"].Value.ToString()!);
            ShowDialog(_suppliers.FirstOrDefault(s => s["id"]?.Value<int>() == id));
        }

        private async void DeleteSelectedAsync()
        {
            if (grid.SelectedRows.Count == 0) { MessageBox.Show("Select a supplier first."); return; }
            var name = grid.SelectedRows[0].Cells["name"].Value.ToString();
            if (MessageBox.Show($"Delete supplier '{name}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            var id = grid.SelectedRows[0].Cells["id"].Value.ToString();
            try { await ApiClient.DeleteAsync($"suppliers/{id}"); LoadSuppliersAsync(); }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }

        private void ShowDialog(JObject? supplier)
        {
            var dlg = new SupplierDialog(supplier);
            if (dlg.ShowDialog() == DialogResult.OK) LoadSuppliersAsync();
        }
    }
}
