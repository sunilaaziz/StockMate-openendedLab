using StockMateUI.Services;
using Newtonsoft.Json.Linq;

namespace StockMateUI.Forms
{
    public class SupplierDialog : Form
    {
        private readonly JObject? _supplier;
        private TextBox txtName = null!, txtCompany = null!, txtEmail = null!, txtPhone = null!, txtAddress = null!;
        private Button btnSave = null!;

        public SupplierDialog(JObject? supplier)
        {
            _supplier = supplier;
            InitializeComponent();
            if (supplier != null) PopulateFields();
        }

        private void InitializeComponent()
        {
            this.Text = _supplier == null ? "Add Supplier" : "Edit Supplier";
            this.Size = new Size(440, 380);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10f);

            int y = 20;
            var fields = new (string label, TextBox box)[]
            {
                ("Contact Name *", txtName    = new TextBox()),
                ("Company Name",   txtCompany = new TextBox()),
                ("Email",          txtEmail   = new TextBox()),
                ("Phone",          txtPhone   = new TextBox()),
                ("Address",        txtAddress = new TextBox()),
            };

            foreach (var (label, box) in fields)
            {
                this.Controls.Add(new Label { Text = label, Location = new Point(30, y), AutoSize = true, ForeColor = Color.FromArgb(51, 65, 85) });
                y += 22;
                box.Location = new Point(30, y); box.Size = new Size(360, 28); box.BorderStyle = BorderStyle.FixedSingle;
                this.Controls.Add(box);
                y += 38;
            }

            btnSave = new Button
            {
                Text = _supplier == null ? "Add Supplier" : "Save Changes",
                Location = new Point(30, y + 10),
                Size = new Size(180, 38),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) => SaveAsync();

            var btnCancel = new Button
            {
                Text = "Cancel", Location = new Point(225, y + 10), Size = new Size(120, 38), FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.AddRange(new Control[] { btnSave, btnCancel });
            this.Height = y + 100;
        }

        private void PopulateFields()
        {
            txtName.Text = _supplier!["name"]?.ToString();
            txtCompany.Text = _supplier["companyName"]?.ToString();
            txtEmail.Text = _supplier["email"]?.ToString();
            txtPhone.Text = _supplier["phone"]?.ToString();
            txtAddress.Text = _supplier["address"]?.ToString();
        }

        private async void SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Name is required."); return; }
            btnSave.Enabled = false;
            try
            {
                var body = new { name = txtName.Text.Trim(), companyName = txtCompany.Text.Trim(), email = txtEmail.Text.Trim(), phone = txtPhone.Text.Trim(), address = txtAddress.Text.Trim() };
                if (_supplier == null)
                    await ApiClient.PostAsync<JObject>("suppliers", body);
                else
                    await ApiClient.PutAsync<JObject>($"suppliers/{_supplier["id"]}", body);

                MessageBox.Show(_supplier == null ? "Supplier added!" : "Supplier updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { btnSave.Enabled = true; }
        }
    }
}
