using StockMateUI.Services;
using Newtonsoft.Json.Linq;

namespace StockMateUI.Forms
{
    public class ProductDialog : Form
    {
        private readonly JObject? _product;
        private TextBox txtName = null!, txtSku = null!, txtCategory = null!, txtDesc = null!, txtPrice = null!, txtStock = null!, txtThreshold = null!;
        private ComboBox cmbSupplier = null!;
        private Button btnSave = null!, btnCancel = null!;
        private List<JObject> _suppliers = new();

        public ProductDialog(JObject? product)
        {
            _product = product;
            InitializeComponent();
            LoadSuppliersAsync();
            if (product != null) PopulateFields();
        }

        private void InitializeComponent()
        {
            bool isEdit = _product != null;
            this.Text = isEdit ? "Edit Product" : "Add New Product";
            this.Size = new Size(460, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10f);

            int y = 20;
            Control[] controls = {
                MakeLabel("Product Name *", ref y),   txtName      = MakeText(ref y),
                MakeLabel("SKU *",          ref y),   txtSku       = MakeText(ref y, !isEdit),
                MakeLabel("Category *",     ref y),   txtCategory  = MakeText(ref y),
                MakeLabel("Description",    ref y),   txtDesc      = MakeText(ref y),
                MakeLabel("Price (PKR) *",  ref y),   txtPrice     = MakeText(ref y),
            };

            var lblStock = MakeLabel(isEdit ? "Low Stock Threshold" : "Initial Stock Qty *", ref y);
            txtStock = MakeText(ref y);

            Label? lblThresh = null;
            if (!isEdit)
            {
                lblThresh = MakeLabel("Low Stock Threshold", ref y);
                txtThreshold = MakeText(ref y);
                txtThreshold.Text = "10";
            }

            var lblSupplier = MakeLabel("Supplier", ref y);
            cmbSupplier = new ComboBox
            {
                Location = new Point(30, y),
                Size = new Size(380, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            y += 40;

            btnSave = new Button
            {
                Text = isEdit ? "Save Changes" : "Add Product",
                Location = new Point(30, y + 10),
                Size = new Size(180, 38),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) => SaveAsync();

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(225, y + 10),
                Size = new Size(130, 38),
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            var allControls = new List<Control>(controls) { lblStock, txtStock, lblSupplier, cmbSupplier, btnSave, btnCancel };
            if (lblThresh != null) allControls.Add(lblThresh);
            if (txtThreshold != null) allControls.Add(txtThreshold);

            this.Controls.AddRange(allControls.ToArray());
            this.Height = y + 100;
        }

        private Label MakeLabel(string text, ref int y)
        {
            var l = new Label { Text = text, Location = new Point(30, y), AutoSize = true, ForeColor = Color.FromArgb(51, 65, 85) };
            y += 22;
            return l;
        }

        private TextBox MakeText(ref int y, bool enabled = true)
        {
            var t = new TextBox { Location = new Point(30, y), Size = new Size(380, 28), BorderStyle = BorderStyle.FixedSingle, Enabled = enabled };
            y += 38;
            return t;
        }

        private async void LoadSuppliersAsync()
        {
            try
            {
                var result = await ApiClient.GetAsync<JArray>("suppliers");
                _suppliers = result?.Select(t => (JObject)t).ToList() ?? new();
                cmbSupplier.Items.Add("— No Supplier —");
                foreach (var s in _suppliers)
                    cmbSupplier.Items.Add($"{s["name"]} ({s["companyName"]}) [ID:{s["id"]}]");
                cmbSupplier.SelectedIndex = 0;
                if (_product != null) PopulateSupplier();
            }
            catch { cmbSupplier.Items.Add("— No Supplier —"); cmbSupplier.SelectedIndex = 0; }
        }

        private void PopulateFields()
        {
            txtName.Text = _product!["name"]?.ToString();
            txtSku.Text = _product["sku"]?.ToString();
            txtCategory.Text = _product["category"]?.ToString();
            txtDesc.Text = _product["description"]?.ToString();
            txtPrice.Text = _product["price"]?.ToString();
            txtStock.Text = _product["lowStockThreshold"]?.ToString();
        }

        private void PopulateSupplier()
        {
            var suppId = _product?["supplierId"]?.Value<int?>();
            if (suppId == null) return;
            for (int i = 0; i < cmbSupplier.Items.Count; i++)
                if (cmbSupplier.Items[i].ToString()?.Contains($"[ID:{suppId}]") == true)
                { cmbSupplier.SelectedIndex = i; break; }
        }

        private async void SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            { MessageBox.Show("Please fill in required fields.", "Validation"); return; }

            btnSave.Enabled = false;
            try
            {
                int? supplierId = null;
                var selSupp = cmbSupplier.SelectedItem?.ToString() ?? "";
                var match = System.Text.RegularExpressions.Regex.Match(selSupp, @"\[ID:(\d+)\]");
                if (match.Success) supplierId = int.Parse(match.Groups[1].Value);

                if (_product == null)
                {
                    await ApiClient.PostAsync<JObject>("products", new
                    {
                        name = txtName.Text.Trim(),
                        sku = txtSku.Text.Trim(),
                        category = txtCategory.Text.Trim(),
                        description = txtDesc.Text.Trim(),
                        price = decimal.Parse(txtPrice.Text),
                        initialStock = int.Parse(txtStock.Text),
                        lowStockThreshold = int.Parse(txtThreshold?.Text ?? "10"),
                        supplierId
                    });
                    MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    int id = _product["id"]!.Value<int>();
                    await ApiClient.PutAsync<JObject>($"products/{id}", new
                    {
                        name = txtName.Text.Trim(),
                        category = txtCategory.Text.Trim(),
                        description = txtDesc.Text.Trim(),
                        price = decimal.Parse(txtPrice.Text),
                        lowStockThreshold = int.Parse(txtStock.Text),
                        supplierId
                    });
                    MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { btnSave.Enabled = true; }
        }
    }
}
